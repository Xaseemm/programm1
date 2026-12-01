using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp2
{
    public class Student
    {

        public string Name { get; set; }
    }
    public class Course
    {
        private Student enrolledStudent;
        public void EnrollStudent(Student student)
        {
enrolledStudent = student;
        }
        public Student GetStudent()
        {
            return enrolledStudent;

        }
    }
}
