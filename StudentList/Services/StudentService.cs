using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentList.Data;
using StudentList.Models;

namespace StudentList.Services
{
    public class StudentService
    {
        private readonly StudentRepository repository = new StudentRepository();
        public List<Student> GetAllStudents()
        {
            return repository.GetAllStudents();
        }
    }
}
