using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentAPI.DTOs;
using StudentAPI.Services;

namespace StudentAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class StudentController : ControllerBase
{
    private readonly IStudentService _service;
    private readonly ILogger<StudentController> _logger;

    public StudentController(IStudentService service, ILogger<StudentController> logger)
    {
        _service = service;
        _logger  = logger;
    }

    // ─── GET /api/student?page=1&pageSize=10 ──────────────────────────────────
    /// <summary>Get all students (paginated).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<StudentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page     = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _service.GetAllAsync(page, pageSize);
        return Ok(result);
    }

    // ─── GET /api/student/{id} ────────────────────────────────────────────────
    /// <summary>Get a student by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(StudentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var student = await _service.GetByIdAsync(id);
        if (student is null)
            return NotFound(new { message = $"Student with ID {id} was not found." });

        return Ok(student);
    }

    // ─── POST /api/student ────────────────────────────────────────────────────
    /// <summary>Create a new student.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(StudentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateStudentDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // ─── PUT /api/student/{id} ────────────────────────────────────────────────
    /// <summary>Update an existing student.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(StudentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateStudentDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var updated = await _service.UpdateAsync(id, dto);
        if (updated is null)
            return NotFound(new { message = $"Student with ID {id} was not found." });

        return Ok(updated);
    }

    // ─── DELETE /api/student/{id} ─────────────────────────────────────────────
    /// <summary>Delete a student by ID.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        bool deleted = await _service.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { message = $"Student with ID {id} was not found." });

        return NoContent();
    }

    // ─── GET /api/student/search?course=Math ──────────────────────────────────
    /// <summary>Search students by course (uses stored procedure).</summary>
    [HttpGet("search")]
    [ProducesResponseType(typeof(IEnumerable<StudentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchByCourse([FromQuery] string course)
    {
        if (string.IsNullOrWhiteSpace(course))
            return BadRequest(new { message = "Course parameter is required." });

        var students = await _service.SearchByCourseAsync(course);
        return Ok(students);
    }
}
