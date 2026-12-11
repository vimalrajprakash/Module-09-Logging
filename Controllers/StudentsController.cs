
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using StudentLoggingAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentLoggingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        // Logger dependency
        private readonly ILogger<StudentsController> _logger;

        // Constructor dependency injection
        public StudentsController(
            ILogger<StudentsController> logger)
        {
            _logger = logger;
        }

        // In-memory student records
        private static readonly List<Student> students =
            new List<Student>
            {
                new Student
                {
                    Id = 1,
                    Name = "Arjun",
                    Department = "Computer Science"
                },
                new Student
                {
                    Id = 2,
                    Name = "Priya",
                    Department = "Information Technology"
                },
                new Student
                {
                    Id = 3,
                    Name = "Karthik",
                    Department = "Electronics"
                }
            };

        // GET: api/students
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            _logger.LogInformation(
                "Retrieved all students. Total count: {StudentCount}",
                students.Count);

            return Ok(students);
        }

        // GET: api/students/1
        [HttpGet("{id:int}")]
        public IActionResult GetStudentById(int id)
        {
            try
            {
                var student = students
                    .FirstOrDefault(s => s.Id == id);

                if (student == null)
                {
                    // Warning log
                    _logger.LogWarning(
                        "Student with ID {StudentId} was not found",
                        id);

                    return NotFound(new
                    {
                        Message = "Student not found."
                    });
                }

                // Information log
                _logger.LogInformation(
                    "Student with ID {StudentId} retrieved successfully",
                    id);

                return Ok(student);
            }
            catch (Exception ex)
            {
                // Error log with exception details
                _logger.LogError(
                    ex,
                    "Unexpected error retrieving student {StudentId}",
                    id);

                return StatusCode(500, new
                {
                    Message = "An unexpected error occurred."
                });
            }
        }

        // POST: api/students
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            if (student.Id <= 0 ||
                string.IsNullOrWhiteSpace(student.Name) ||
                string.IsNullOrWhiteSpace(student.Department))
            {
                _logger.LogWarning(
                    "Invalid student details submitted");

                return BadRequest(new
                {
                    Message = "Valid student details are required."
                });
            }

            if (students.Any(s => s.Id == student.Id))
            {
                _logger.LogWarning(
                    "Duplicate student ID {StudentId}",
                    student.Id);

                return Conflict(new
                {
                    Message = "Student ID already exists."
                });
            }

            students.Add(student);

            _logger.LogInformation(
                "Student {StudentId} added successfully",
                student.Id);

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = student.Id },
                student);
        }

        // DELETE: api/students/1
        [HttpDelete("{id:int}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = students
                .FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                _logger.LogWarning(
                    "Cannot delete student {StudentId}: not found",
                    id);

                return NotFound(new
                {
                    Message = "Student not found."
                });
            }

            students.Remove(student);

            _logger.LogInformation(
                "Student {StudentId} deleted successfully",
                id);

            return Ok(new
            {
                Message = "Student deleted successfully."
            });
        }

        // GET: api/students/simulate-error
        // Educational error logging demonstration
        [HttpGet("simulate-error")]
        public IActionResult SimulateError(
            [FromServices] IWebHostEnvironment environment)
        {
            // Allow simulation only during development
            if (!environment.IsDevelopment())
            {
                return NotFound();
            }

            try
            {
                throw new InvalidOperationException(
                    "Simulated student API error.");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error in student API demonstration");

                return StatusCode(500, new
                {
                    Message = "An unexpected error occurred."
                });
            }
        }
    }
}
