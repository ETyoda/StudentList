using System;
using System.Collections.Generic;
using System.Linq; 
using System.Text;
using System.Threading.Tasks;
using StudentList.Models;
using System.Data.SqlClient;

namespace StudentList.Data
{
    internal class StudentRepository
    {
        private readonly string connectionString = "Data Source='YodG\\SQLEXPRESS';Initial Catalog=StudentList;Integrated Security=True;TrustServerCertificate=True";
        public List <Student> GetAllStudents()
        {
            Student students = new Student();
            using(SqlConnection conn = new SqlConnection(connectionString)) 
            {
                string query = "SELECT * FROM Student";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                using(SqlReader reader = cmd.ExecuteReader()) {
                    students.

        }


    }
}
