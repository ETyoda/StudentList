using System;
using System.Collections.Generic;
using System.Linq; 
using System.Text;
using System.Threading.Tasks;
using StudentList.Models;
//using System.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace StudentList.Data
{
    public class StudentRepository
    {
        public List<Student> GetAllStudents()
        {
          using  StudentDbContext Students = new StudentDbContext();
          return Context.Students.ToList();
        }


    }
}
