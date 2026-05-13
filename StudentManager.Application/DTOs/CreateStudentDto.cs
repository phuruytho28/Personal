using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManager.Application.DTOs
{
    public class CreateStudentDto
    {
        public int id { get; set; }
        public string Name { get; set; }

        public int Age { get; set; }

        public string ClassName { get; set; }
    }
}
