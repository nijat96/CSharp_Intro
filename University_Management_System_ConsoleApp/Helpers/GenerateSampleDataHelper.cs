using System;
using System.Collections.Generic;
using System.Text;
using University_Management_System_ConsoleApp.Entities;

namespace University_Management_System_ConsoleApp.Helpers
{
    internal class GenerateSampleDataHelper
    {
        public static void GenerateSampleData(out List<Student> students,out List<Teacher> teachers,out List<Administrator> administrators)
        {
            students = new List<Student>
            {
                new Student("Alice", "Johnson", 20, "alice.johnson@example.com", "ID001", "S1001", "Engineering", 60, 2),
                new Student("Bob", "Smith", 22, "bob.smith@example.com", "ID002", "S1002", "Computer Science", 70, 3),
                new Student("Charlie", "Brown", 19, "charlie.brown@example.com", "ID003", "S1003", "Mathematics", 80, 1),
                new Student("Diana", "Miller", 21, "diana.miller@example.com", "ID004", "S1004", "Business", 90, 2),
                new Student("Ethan", "Williams", 23, "ethan.williams@example.com", "ID005", "S1005", "Physics", 50, 4)
            };
            teachers = new List<Teacher>
            {
                new Teacher("John", "Anderson", 45, "john.anderson@university.edu", "T001", "Computer Science", "Programming Fundamentals", 4500.00m, 20),
                new Teacher("Emily", "Clark", 38, "emily.clark@university.edu", "T002", "Mathematics", "Calculus", 4200.00m, 15),
                new Teacher("Michael", "Brown", 50, "michael.brown@university.edu", "T003", "Physics", "Quantum Mechanics", 4800.00m, 25),
                new Teacher("Sarah", "Davis", 33, "sarah.davis@university.edu", "T004", "Literature", "English Poetry", 4000.00m, 10),
                new Teacher("David", "Wilson", 41, "david.wilson@university.edu", "T005", "Engineering", "Thermodynamics", 4600.00m, 18)
            };
            administrators = new List<Administrator>
            {
                new Administrator("Laura", "Mitchell", 40, "laura.mitchell@university.edu", "A001", "Dean", "Engineering", 1),
                new Administrator("James", "Harris", 52, "james.harris@university.edu", "A002", "Vice Chancellor", "Administration", 5),
                new Administrator("Sophia", "Martinez", 35, "sophia.martinez@university.edu", "A003", "Head of Department", "Computer Science", 2),
                new Administrator("Robert", "Thompson", 47, "robert.thompson@university.edu", "A004", "Registrar", "Academic Affairs", 4),
                new Administrator("Olivia", "Walker", 42, "olivia.walker@university.edu", "A005", "Director", "Student Services", 3)
            };
        }
    }
}
