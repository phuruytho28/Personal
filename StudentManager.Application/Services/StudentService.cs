using AutoMapper;
using StudentManager.Application.DTOs;
using StudentManager.Application.Interfaces;
using StudentManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManager.Application.Services
{
    public class StudentService
    {
        private readonly IStudentRepository _repo;
        private readonly IMapper _mapper;

        public StudentService(IStudentRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<List<StudentDto>> GetStudents()
        {
            var students = await _repo.GetAllAsync();

            return _mapper.Map<List<StudentDto>>(students);
        }

        public async Task AddStudent(CreateStudentDto dto)
        {
            var student = _mapper.Map<Student>(dto);

            await _repo.AddAsync(student);
        }
        public async Task<List<StudentDto>> Search(string? name, int page, int pageSize)
        {
            var students = await _repo.SearchAsync(name, page, pageSize);

            return _mapper.Map<List<StudentDto>>(students);
        }
    }
}
