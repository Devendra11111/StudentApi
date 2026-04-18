using StudentAPI.DTOs;

namespace StudentAPI.Services;

public interface IStudentService
{
    Task<PagedResult<StudentDto>> GetAllAsync(int page, int pageSize);
    Task<StudentDto?> GetByIdAsync(int id);
    Task<StudentDto> CreateAsync(CreateStudentDto dto);
    Task<StudentDto?> UpdateAsync(int id, UpdateStudentDto dto);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<StudentDto>> SearchByCourseAsync(string course);
}
