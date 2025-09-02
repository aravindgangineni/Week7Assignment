using Microsoft.AspNetCore.Mvc;
using StudentWebApi.Models;
using StudentWebApi.Models.StudentWebApi.Models;

namespace StudentWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private static List<Student> students = new List<Student>
        {
            new Student { Rn = 1, Name = "Varudhini", Batch = "CSE", Marks = 90 },
            new Student { Rn = 2, Name = "Adoor", Batch = "IT", Marks = 85 },
            new Student { Rn = 3, Name = "Kavya", Batch = "ECE", Marks = 88 }
        };

        [HttpGet]
        public IActionResult GetAll() => Ok(students);

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var student = students.FirstOrDefault(s => s.Rn == id);
            if (student == null) return NotFound();
            return Ok(student);
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            students.Add(student);
            return Ok(student);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Student updated)
        {
            var student = students.FirstOrDefault(s => s.Rn == id);
            if (student == null) return NotFound();

            student.Name = updated.Name;
            student.Batch = updated.Batch;
            student.Marks = updated.Marks;

            return Ok(student);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var student = students.FirstOrDefault(s => s.Rn == id);
            if (student == null) return NotFound();

            students.Remove(student);
            return Ok();
        }
    }
}
