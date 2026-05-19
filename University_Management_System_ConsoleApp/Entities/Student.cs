using System;
using System.Collections.Generic;
using System.Text;

namespace University_Management_System_ConsoleApp.Entities
{
    internal class Student : Person
    {
        public string studentNumber;
        public string faculty;
        public double gpa;
        public int year;
        public bool isActive;

        public Student(string firstName, string lastName, int age, string email, string id,
                        string studentNumber, string faculty, double gpa, int year) : 
                            base(firstName, lastName, age, email, id)
        {
            this.studentNumber = studentNumber;
            this.faculty = faculty;
            this.gpa = gpa;
            this.year = year;
            this.isActive = false;
        }

        public void DisplayStudentInfo()
        {
            DisplayInfo();
            Console.WriteLine($"Student Number: {studentNumber}");
            Console.WriteLine($"Faculty: {faculty}");
            Console.WriteLine($"GPA: {gpa}");
            Console.WriteLine($"Year: {year}");
            Console.WriteLine("--------------------------------------------------------");
        }

        public void CalculateScholarship(Student student)
        {
            if (student.gpa >= 90)
            {
                Console.WriteLine($"Scolarship for {student.FullName()}: 500 AZN");
            }
            else if (student.gpa >= 80)
            {
                Console.WriteLine($"Scolarship for {student.FullName()}: 350 AZN");
            }
            else if (student.gpa >= 70)
            {
                Console.WriteLine($"Scolarship for {student.FullName()}: 200 AZN");
            }
            else
            {
                Console.WriteLine($"Scolarship for {student.FullName()}: 0 AZN");
            }
            //GPA ≥ 90: 500 AZN
            //GPA ≥ 80: 350 AZN
            //GPA ≥ 70: 200 AZN
            //GPA < 70: 0 AZN
        }
    }
}
