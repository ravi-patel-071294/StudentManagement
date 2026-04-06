using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.API.DTOs;
using StudentManagement.API.Exceptions;
using StudentManagement.API.Services.Interfaces;

namespace StudentManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [Produces("application/json")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentsController(IStudentService service)
        {
            _service = service;
        }

        // GET api/students
        /// <summary>Fetch all students</summary>
        /// <remarks>
        /// Returns every student in the database. Make sure you pass a valid Bearer token,
        /// otherwise you'll get a 401.
        /// </remarks>
        /// <response code="200">Got the list back fine</response>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var students = await _service.GetAllStudents();
            return Ok(ApiResponse<object>.Success(students));
        }

        // GET api/students/5
        /// <summary>Fetch a single student by their ID</summary>
        /// <param name="id">The student's ID from the database</param>
        /// <remarks>If the ID doesn't exist you'll get a 404 back.</remarks>
        /// <response code="200">Student found, data returned</response>
        /// <response code="404">Couldn't find a student with that ID</response>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _service.GetStudentById(id);
            if (student == null)
                throw new NotFoundException($"Student with ID {id} not found.");

            return Ok(ApiResponse<object>.Success(student));
        }

        // POST api/students
        /// <summary>Add a new student</summary>
        /// <remarks>
        /// Pass Name, Email, Age and Course in the body. Don't include CreatedDate,
        /// that gets set on the server automatically.
        /// </remarks>
        /// <response code="201">Student was added successfully</response>
        /// <response code="400">Something was missing or invalid in the request body</response>
        [HttpPost]
        public async Task<IActionResult> Post(StudentCreateRequest request)
        {
            await _service.AddStudent(request);
            return StatusCode(201, ApiResponse<object>.Success(null, "Student created successfully.", 201));
        }

        // PUT api/students/5
        /// <summary>Update a student's details</summary>
        /// <param name="id">ID of the student you want to update</param>
        /// <param name="request">The fields you want to change</param>
        /// <remarks>
        /// You can only update Name, Email, Age and Course.
        /// The ID and CreatedDate stay as they are.
        /// </remarks>
        /// <response code="200">Updated successfully</response>
        /// <response code="404">No student found with that ID</response>
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, StudentUpdateRequest request)
        {
            await _service.UpdateStudent(id, request);
            return Ok(ApiResponse<object>.Success(null, "Student updated successfully."));
        }

        // DELETE api/students/5
        /// <summary>Remove a student from the system</summary>
        /// <param name="id">ID of the student to remove</param>
        /// <remarks>This is permanent, there's no soft delete here.</remarks>
        /// <response code="200">Student removed successfully</response>
        /// <response code="404">No student found with that ID</response>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteStudent(id);
            return Ok(ApiResponse<object>.Success(null, "Student deleted successfully."));
        }
    }
}
