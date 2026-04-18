using StudentAPI.Models;

namespace StudentAPI.Repositories;

public interface IStudentRepository
{
    Task<(IEnumerable<Student> Students, int TotalCount)> GetAllAsync(int page, int pageSize);
    Task<Student?> GetByIdAsync(int id);
    Task<Student> CreateAsync(Student student);
    Task<bool> UpdateAsync(Student student);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsByEmailAsync(string email, int? excludeId = null);

    // Stored procedure example
    Task<IEnumerable<Student>> SearchByCourseAsync(string course);
}
