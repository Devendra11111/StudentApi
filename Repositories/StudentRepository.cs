using Microsoft.Data.SqlClient;
using StudentAPI.Models;

namespace StudentAPI.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly string _connectionString;
    private readonly ILogger<StudentRepository> _logger;

    public StudentRepository(IConfiguration configuration, ILogger<StudentRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
        _logger = logger;
    }

    // ─── Helper: map SqlDataReader → Student ─────────────────────────────────
    private static Student MapStudent(SqlDataReader reader) => new()
    {
        Id          = reader.GetInt32(reader.GetOrdinal("Id")),
        Name        = reader.GetString(reader.GetOrdinal("Name")),
        Email       = reader.GetString(reader.GetOrdinal("Email")),
        Age         = reader.GetInt32(reader.GetOrdinal("Age")),
        Course      = reader.GetString(reader.GetOrdinal("Course")),
        CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
    };

    // ─── GET ALL (with pagination) ────────────────────────────────────────────
    public async Task<(IEnumerable<Student> Students, int TotalCount)> GetAllAsync(int page, int pageSize)
    {
        var students   = new List<Student>();
        int totalCount = 0;
        int offset     = (page - 1) * pageSize;

        const string sql = @"
            SELECT Id, Name, Email, Age, Course, CreatedDate
            FROM   Students
            ORDER  BY Id
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

            SELECT COUNT(*) FROM Students;";

        await using var conn    = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, conn);
        command.Parameters.AddWithValue("@Offset",   offset);
        command.Parameters.AddWithValue("@PageSize", pageSize);

        await conn.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
            students.Add(MapStudent(reader));

        if (await reader.NextResultAsync() && await reader.ReadAsync())
            totalCount = reader.GetInt32(0);

        _logger.LogInformation("Fetched {Count} students (page {Page})", students.Count, page);
        return (students, totalCount);
    }

    // ─── GET BY ID ────────────────────────────────────────────────────────────
    public async Task<Student?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT Id, Name, Email, Age, Course, CreatedDate
            FROM   Students
            WHERE  Id = @Id;";

        await using var conn    = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, conn);
        command.Parameters.AddWithValue("@Id", id);

        await conn.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
            return MapStudent(reader);

        return null;
    }

    // ─── CREATE ───────────────────────────────────────────────────────────────
    public async Task<Student> CreateAsync(Student student)
    {
        const string sql = @"
            INSERT INTO Students (Name, Email, Age, Course)
            OUTPUT INSERTED.Id, INSERTED.CreatedDate
            VALUES (@Name, @Email, @Age, @Course);";

        await using var conn    = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, conn);
        command.Parameters.AddWithValue("@Name",   student.Name);
        command.Parameters.AddWithValue("@Email",  student.Email);
        command.Parameters.AddWithValue("@Age",    student.Age);
        command.Parameters.AddWithValue("@Course", student.Course);

        await conn.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            student.Id          = reader.GetInt32(0);
            student.CreatedDate = reader.GetDateTime(1);
        }

        _logger.LogInformation("Created student with Id {Id}", student.Id);
        return student;
    }

    // ─── UPDATE ───────────────────────────────────────────────────────────────
    public async Task<bool> UpdateAsync(Student student)
    {
        const string sql = @"
            UPDATE Students
            SET    Name   = @Name,
                   Email  = @Email,
                   Age    = @Age,
                   Course = @Course
            WHERE  Id     = @Id;";

        await using var conn    = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, conn);
        command.Parameters.AddWithValue("@Id",     student.Id);
        command.Parameters.AddWithValue("@Name",   student.Name);
        command.Parameters.AddWithValue("@Email",  student.Email);
        command.Parameters.AddWithValue("@Age",    student.Age);
        command.Parameters.AddWithValue("@Course", student.Course);

        await conn.OpenAsync();
        int rows = await command.ExecuteNonQueryAsync();

        _logger.LogInformation("Updated student Id {Id}, rows affected: {Rows}", student.Id, rows);
        return rows > 0;
    }

    // ─── DELETE ───────────────────────────────────────────────────────────────
    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM Students WHERE Id = @Id;";

        await using var conn    = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, conn);
        command.Parameters.AddWithValue("@Id", id);

        await conn.OpenAsync();
        int rows = await command.ExecuteNonQueryAsync();

        _logger.LogInformation("Deleted student Id {Id}, rows affected: {Rows}", id, rows);
        return rows > 0;
    }

    // ─── EMAIL UNIQUENESS CHECK ───────────────────────────────────────────────
    public async Task<bool> ExistsByEmailAsync(string email, int? excludeId = null)
    {
        string sql = excludeId.HasValue
            ? "SELECT COUNT(1) FROM Students WHERE Email = @Email AND Id <> @ExcludeId;"
            : "SELECT COUNT(1) FROM Students WHERE Email = @Email;";

        await using var conn    = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, conn);
        command.Parameters.AddWithValue("@Email", email);
        if (excludeId.HasValue)
            command.Parameters.AddWithValue("@ExcludeId", excludeId.Value);

        await conn.OpenAsync();
        int count = (int)(await command.ExecuteScalarAsync() ?? 0);
        return count > 0;
    }

    // ─── SEARCH BY COURSE (via Stored Procedure) ──────────────────────────────
    public async Task<IEnumerable<Student>> SearchByCourseAsync(string course)
    {
        var students = new List<Student>();

        await using var conn    = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("usp_GetStudentsByCourse", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@Course", course);

        await conn.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
            students.Add(MapStudent(reader));

        return students;
    }
}
