using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace inheritanceExercise
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string message = "NOT APPLICABLE";
            PostGraduateStudent obj = new PostGraduateStudent();
            WriteLine("Enter your student ID:");
            int ID = Convert.ToInt32(ReadLine());
            WriteLine("Enter your student Name:");
            string name1 = ReadLine();
             name1 = name1.ToUpper();
            WriteLine("Enter Course:");
            string course1 = ReadLine();
            WriteLine("Enter your Test Mark:");
            int testMark1 = Convert.ToInt32(ReadLine());
            WriteLine("Enter your Exam Mark:");
            int examMark1 = Convert.ToInt32(ReadLine());
            WriteLine("Are you a PostGraduate student(Y/N)");
            string option = ReadLine();
            if (option == "Y")
            {
                WriteLine("What is your research topic");
                string topic = ReadLine();
                obj.ResearchTopic = topic;

            }
            else {
                obj.ResearchTopic = message;
            }


                obj.StudentID = ID;
            obj.Course= course1;
            obj.ExamMark= examMark1;
            obj.TestMark= testMark1;
            obj.Name = name1;
            obj.DisplayStudentInfo();
            obj.CalculateFinalMark();
            obj.CalculateFinalMark();



        }
    }
}
