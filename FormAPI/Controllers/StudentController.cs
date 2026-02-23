using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FormAPI.Models;

namespace FormAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly StudentDBContext _context;
        public StudentController(StudentDBContext context) {
            
            _context = context;
        }

        // ==============================
        // 1️⃣ GET ALL STUDENTS
        // ==============================
        // URL: GET api/student
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetAllStudents()
        {
            var students = await _context.Student.ToListAsync();
            return Ok(students);
        }

        // ==============================
        // 2️⃣ GET STUDENT BY ID
        // ==============================
        // URL: GET api/student/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetStudentById(int id)
        {
            var student = await _context.Student.FindAsync(id);

            if (student == null)
            {
                return NotFound(); // 404 if student not found
            }

            return Ok(student);
        }

        // ==============================
        // 3️⃣ ADD NEW STUDENT
        // ==============================
        // URL: POST api/student
        [HttpPost]
        public async Task<ActionResult<Student>> CreateStudent(Student student)
        {
            // Make sure Id is 0 so database auto-generates it
            student.Id = 0;

            _context.Student.Add(student);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = student.Id },
                student
            );
        }

        // ==============================
        // 4️⃣ UPDATE STUDENT
        // ==============================
        // URL: PUT api/student/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, Student student)
        {
            if (id != student.Id)
            {
                return BadRequest(); // 400 if ID mismatch
            }

            _context.Entry(student).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent(); // 204 Success (no data returned)
        }

        // ==============================
        // 5️⃣ DELETE STUDENT
        // ==============================
        // URL: DELETE api/student/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Student.FindAsync(id);

            if (student == null)
            {
                return NotFound(); // 404 if not found
            }

            _context.Student.Remove(student);
            await _context.SaveChangesAsync();

            return NoContent(); // 204 Success
        }
    }
}
}
