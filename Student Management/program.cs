using System;

namespace StudentAdmissionManagement
{
    class Student
    {
        private int studentId;
        private string studentName;
        private string course;

        // Default Constructor
        public Student()
        {
            studentId = 0;
            studentName = "Unknown";
            course = "Not Assigned";
        }

        // Parameterized Constructor
        public Student(int id, string name, string courseName)
        {
            studentId = id;
            studentName = name;
            course = courseName;
        }

        public void DisplayDetails()
        {
            Console.WriteLine("------ Student Details ------");
            Console.WriteLine("Student ID : " + studentId);
            Console.WriteLine("Student Name : " + studentName);
            Console.WriteLine("Course : " + course);
            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student(41, "Darshan K H", "B.Tech CSE");
            Student s2 = new Student(44, "Rahul K H", "B.Tech CSE");

            s1.DisplayDetails();
            s2.DisplayDetails();

            Console.ReadKey();
        }
    }
}