using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Models
{
    internal class Course
    {
       // public int id;
        public string name;
        public List<Student> students = new List<Student>();

        public Course(string name )
        {
            this.name = name;
        }

        public void AddStudent(Student student)
        {
            students.Add(student);
            Console.WriteLine($"Student: {student.name} added!");
        }
        public void ShowStudents()
        {
            int count = 1;
            Console.WriteLine($"Course: {name}");
            foreach(var item in students)
            {
                Console.WriteLine($"{count}. {item.name}");
                count++;
            }
            Console.WriteLine($"Total: {students.Count.ToString()}");
        }

    }
}
