using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Console;

namespace inheritanceExercise
{
    internal class PostGraduateStudent : Student
    {
        private string researchTopic;
        public string ResearchTopic
        {
            get { return researchTopic; }
            set { researchTopic = value; }
        }
        public override void DisplayStudentInfo()
        {
            WriteLine("Student ID:" + StudentID);
            WriteLine("Student Name:" + Name.Trim());
            WriteLine("course:" + Course.Trim());
            WriteLine("Test Mark:" + TestMark);
            WriteLine("Exam Mark:" + ExamMark);
            WriteLine("Research TopiC :" + researchTopic.Trim());

        }


    }
}
