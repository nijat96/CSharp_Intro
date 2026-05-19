using System;
using System.Collections.Generic;
using System.Text;
using University_Management_System_ConsoleApp.Entities;

namespace University_Management_System_ConsoleApp.Helpers
{
    internal class StatisticsHelper
    {
        public static void DisplayStatistics(List<Student> students, List<Teacher> teachers, List<Administrator> administrators)
        {
            var activeStudentsCount = students.Count(x => x.isActive);
            Console.WriteLine("University Statistics:");
            Console.WriteLine($"Total Active Students: {activeStudentsCount}");
            Console.WriteLine($"Total Teachers: {teachers.Count}");
            Console.WriteLine($"Total Administrators: {administrators.Count}");
            if (activeStudentsCount > 0)
            {
                double averageGPA = CalculateAverageGPA(students);
                Console.WriteLine($"Average GPA of Students: {averageGPA}");

                double scholarshipEligibleCount = students.Count(x => x.gpa >= 70 && x.isActive);
                double totalScolarshipAmount = CalculateTotalScolarshipAmount(students);
                Console.WriteLine($"{scholarshipEligibleCount} students gains {totalScolarshipAmount}");
            }
        }

        private static double CalculateAverageGPA(List<Student> students)
        {
            double totalGPA = 0;
            foreach (var student in students)
            {
                if (student.isActive)
                {
                    totalGPA += student.gpa;
                }
            }
            return totalGPA / students.Count;
        }

        private static double CalculateTotalScolarshipAmount(List<Student> students)
        {
            double totalScolarship = 0;
            foreach (var student in students)
            {
                if(!student.isActive)
                {
                    continue;
                }
                if (student.gpa >= 90)
                {
                    totalScolarship += 500;
                }
                else if (student.gpa >= 80)
                {
                    totalScolarship += 350;
                }
                else if (student.gpa >= 70)
                {
                    totalScolarship += 200;
                }
            }
            return totalScolarship;
        }
    }
}
