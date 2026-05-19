using System;
using System.Collections.Generic;
using System.Text;

namespace University_Management_System_ConsoleApp.Entities
{
    internal class Teacher : Person
    {
        public string department;
        public string mainSubject;
        public decimal baseSalary;
        public int experienceYears;

        public Teacher(string firstName, string lastName, int age, string email, string id,
                        string department, string mainSubject, decimal baseSalary, int experienceYears) :
                            base(firstName, lastName, age, email, id)
        {
            this.department = department;
            this.mainSubject = mainSubject;
            this.baseSalary = baseSalary;
            this.experienceYears = experienceYears;
        }

        public void DisplayTeacherInfo()
        {
            DisplayInfo();
            Console.WriteLine($"Department: {department}");
            Console.WriteLine($"Main Subject: {mainSubject}");
            Console.WriteLine($"Base Salary: {baseSalary} AZN");
            Console.WriteLine($"Experience Years: {experienceYears}");
        }

        public void CalculateSalary(Teacher teacher)
        {
            decimal experienceBonus = teacher.experienceYears * 50;
            decimal totalSalary = teacher.baseSalary + experienceBonus;
            Console.WriteLine($"Total Salary for {teacher.FullName()}: {totalSalary} AZN");
        }
    }
}
