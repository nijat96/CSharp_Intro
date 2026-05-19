using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Models
{
    internal class Student
    {
        public int id;
        public string name;
        public string courseName;
        public int age;

        public Student()
        {
            
        }
        public Student(int id, string name, string courseName, int age)
        {
            this.id = id;
            this.name = name;
            this.courseName = courseName;
            this.age = age;
        }
    }
}
