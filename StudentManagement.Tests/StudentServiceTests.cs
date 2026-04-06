using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using StudentManagement.API.DTOs;
using StudentManagement.API.Exceptions;
using StudentManagement.API.Models;
using StudentManagement.API.Repositories.Interfaces;
using StudentManagement.API.Services;

namespace StudentManagement.Tests
{
    [TestFixture]
    public class StudentServiceTests
    {
        private Mock<IStudentRepository> _repoMock;
        private StudentService _service;

        [SetUp]
        public void Setup()
        {
            _repoMock = new Mock<IStudentRepository>();
            var logger = new Mock<ILogger<StudentService>>();
            _service = new StudentService(_repoMock.Object, logger.Object);
        }

        [Test]
        public async Task GetAllStudents_ShouldReturnAllStudents()
        {
            var students = new List<Student>
            {
                new Student { Id = 1, Name = "John", Email = "john@test.com", Age = 20, Course = "CS" }
            };
            _repoMock.Setup(r => r.GetAll()).ReturnsAsync(students);

            var result = await _service.GetAllStudents();

            Assert.That(result.Count(), Is.EqualTo(1));
        }

        [Test]
        public async Task GetStudentById_ShouldReturnStudent_WhenFound()
        {
            var student = new Student { Id = 1, Name = "John" };
            _repoMock.Setup(r => r.GetById(1)).ReturnsAsync(student);

            var result = await _service.GetStudentById(1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Name, Is.EqualTo("John"));
        }

        [Test]
        public async Task GetStudentById_ShouldReturnNull_WhenNotFound()
        {
            _repoMock.Setup(r => r.GetById(99)).ReturnsAsync((Student)null);

            var result = await _service.GetStudentById(99);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task AddStudent_ShouldCallRepositoryOnce()
        {
            var request = new StudentCreateRequest
            {
                Name = "Jane",
                Email = "jane@test.com",
                Age = 22,
                Course = "Math"
            };

            await _service.AddStudent(request);

            _repoMock.Verify(r => r.Add(request), Times.Once);
        }

        [Test]
        public async Task UpdateStudent_ShouldCallRepositoryWithCorrectId()
        {
            var request = new StudentUpdateRequest
            {
                Name = "Jane Updated",
                Email = "jane@test.com",
                Age = 23,
                Course = "Science"
            };

            await _service.UpdateStudent(1, request);

            _repoMock.Verify(r => r.Update(1, request), Times.Once);
        }

        [Test]
        public async Task DeleteStudent_ShouldCallRepositoryOnce()
        {
            await _service.DeleteStudent(1);

            _repoMock.Verify(r => r.Delete(1), Times.Once);
        }

        [Test]
        public void UpdateStudent_ShouldThrowNotFoundException_WhenStudentDoesNotExist()
        {
            var request = new StudentUpdateRequest { Name = "X", Email = "x@x.com", Age = 20, Course = "X" };
            _repoMock.Setup(r => r.Update(99, request))
                     .ThrowsAsync(new NotFoundException("Student with ID 99 not found."));

            Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateStudent(99, request));
        }

        [Test]
        public void DeleteStudent_ShouldThrowNotFoundException_WhenStudentDoesNotExist()
        {
            _repoMock.Setup(r => r.Delete(99))
                     .ThrowsAsync(new NotFoundException("Student with ID 99 not found."));

            Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteStudent(99));
        }
    }
}
