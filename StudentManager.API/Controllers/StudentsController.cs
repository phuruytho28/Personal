using Microsoft.AspNetCore.Mvc;
using StudentManager.Application.DTOs;
using StudentManager.Application.Services;
using StudentManager.Domain.Entities;

namespace StudentManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly StudentService _service;

        public StudentsController(StudentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.GetStudents());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateStudentDto dto)
        {
            await _service.AddStudent(dto);

            return Ok();
        }
        [HttpGet("search")]
        public async Task<IActionResult> Search( string? name, int page = 1, int pageSize = 10)
        {
            var result = await _service.Search(name, page, pageSize);

            return Ok(result);
        }
    }
}
