
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentDirectoryAPI.Data;
using StudentDirectoryAPI.Models;
using StudentDirectoryEFAPI.Controllers;



namespace StudentDirectoryEFAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StudentsController> _logger;
        

        public StudentsController(ApplicationDbContext context, ILogger<StudentsController> logger )
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/students
        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _context.Students.ToListAsync();

            return Ok(students);
        }

        // GET: api/students/1

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            try
            {
                var student = await _context.Students.FindAsync(id);

                if (student == null)
                {
                    _logger.LogWarning(
                        "Student with ID {StudentId} was not found",
                        id
                    );

                    return NotFound("Student not found");
                }

                _logger.LogInformation(
                    "Student with ID {StudentId} retrieved successfully",
                    id
                );

                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "An unexpected error occurred while retrieving student {StudentId}",
                    id
                );

                return StatusCode(500, "An unexpected error occurred.");
            }
        }


        // POST: api/students
        [HttpPost]
        public async Task<IActionResult> AddStudent(Student student)
        {
            _context.Students.Add(student);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = student.Id },
                student
            );
        }

        

        // DELETE: api/students/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound("Student not found");
            }

            _context.Students.Remove(student);

            await _context.SaveChangesAsync();

            return Ok("Student deleted successfully");
        }
    }
}
