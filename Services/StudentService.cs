using StudentAPI.DTOs;
using StudentAPI.Models;
using StudentAPI.Repositories;

namespace StudentAPI.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repository;
    private readonly ILogger<StudentService> _logger;

    public StudentService(IStudentRepository repository, ILogger<StudentService> logger)
    {
        _repository = repository;
        _logger     = logger;
    }

    // ─── GET ALL (paginated) ──────────────────────────────────────────────────
    public async Task<PagedResult<StudentDto>> GetAllAsync(int page, int pageSize)
    {
        if (page     < 1)  page     = 1;
        if (pageSize < 1)  pageSize = 10;
        if (pageSize > 100) pageSize = 100; // cap page size

        var (students, totalCount) = await _repository.GetAllAsync(page, pageSize);

        return new PagedResult<StudentDto>
        {
            Data       = students.Select(MapToDto),
            TotalCount = totalCount,
            Page       = page,
            PageSize   = pageSize
        };
    }

    // ─── GET BY ID ────────────────────────────────────────────────────────────
    public async Task<StudentDto?> GetByIdAsync(int id)
    {
        var student = await _repository.GetByIdAsync(id);
        return student is null ? null : MapToDto(student);
    }

    // ─── CREATE ───────────────────────────────────────────────────────────────
    public async Task<StudentDto> CreateAsync(CreateStudentDto dto)
    {
        bool emailTaken = await _repository.ExistsByEmailAsync(dto.Email);
        if (emailTaken)
            throw new InvalidOperationException($"Email '{dto.Email}' is already in use.");

        var student = new Student
        {
            Name   = dto.Name.Trim(),
            Email  = dto.Email.Trim().ToLowerInvariant(),
            Age    = dto.Age,
            Course = dto.Course.Trim()
        };

        var created = await _repository.CreateAsync(student);
        _logger.LogInformation("Student created: {Id} – {Name}", created.Id, created.Name);
        return MapToDto(created);
    }

    // ─── UPDATE ───────────────────────────────────────────────────────────────
    public async Task<StudentDto?> UpdateAsync(int id, UpdateStudentDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return null;

        bool emailTaken = await _repository.ExistsByEmailAsync(dto.Email, excludeId: id);
        if (emailTaken)
            throw new InvalidOperationException($"Email '{dto.Email}' is already used by another student.");

        existing.Name   = dto.Name.Trim();
        existing.Email  = dto.Email.Trim().ToLowerInvariant();
        existing.Age    = dto.Age;
        existing.Course = dto.Course.Trim();

        bool updated = await _repository.UpdateAsync(existing);
        if (!updated) return null;

        _logger.LogInformation("Student updated: {Id}", id);
        return MapToDto(existing);
    }

    // ─── DELETE ───────────────────────────────────────────────────────────────
    public async Task<bool> DeleteAsync(int id)
    {
        bool deleted = await _repository.DeleteAsync(id);
        if (deleted) _logger.LogInformation("Student deleted: {Id}", id);
        return deleted;
    }

    // ─── SEARCH BY COURSE ─────────────────────────────────────────────────────
    public async Task<IEnumerable<StudentDto>> SearchByCourseAsync(string course)
    {
        var students = await _repository.SearchByCourseAsync(course);
        return students.Select(MapToDto);
    }

    // ─── MAPPING ─────────────────────────────────────────────────────────────
    private static StudentDto MapToDto(Student s) => new()
    {
        Id          = s.Id,
        Name        = s.Name,
        Email       = s.Email,
        Age         = s.Age,
        Course      = s.Course,
        CreatedDate = s.CreatedDate
    };
}
