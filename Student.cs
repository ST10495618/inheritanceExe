using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace inheritanceExercise
{
    internal class Student
    {
        private int studentID;
        private string name;
        private string course;
        private int testMark;
        private int examMark;
       

        public int StudentID
        {
            get { return studentID; }
            set { studentID = value; }
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public string Course
        {
            get { return course; }
            set { course = value; }
        }
        public int TestMark
        {
            get { return testMark; }
            set { testMark = value; }
        }
        public int ExamMark
        {
            get { return examMark; }
            set { examMark = value; }
        }

        public virtual void DisplayStudentInfo()
        {
            WriteLine("Student ID:"+ studentID);
            WriteLine("Student Name:"+ name.Trim());
            WriteLine("course:"+ course.Trim());
            WriteLine("Test Mark:"+testMark);
            WriteLine("Exam Mark:"+ examMark );

        }
        public double CalculateFinalMark()
        {
            double finalMark = testMark * 0.4 + examMark * 0.6;
            return finalMark;

        }
        public double CalculateFinalMark(double bonus) 
        {
            double finalMark = testMark * 0.4 + examMark * 0.6 + bonus;
            return finalMark;
        }
    }
}
    