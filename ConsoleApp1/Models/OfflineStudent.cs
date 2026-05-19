using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Models
{
    internal class OfflineStudent : Student
    {
        public string roomNo;

        public OfflineStudent(int id, string name, string courseName, int age, string roomNo) : base(id, name, courseName, age)
        {
            this.roomNo = roomNo;
        }

        public void Display()
        {
            Console.WriteLine($"Id: {id}, Name: {name}, CourseName: {courseName}, Age: {age}, RoomNo: {roomNo}");
        }
    }
}
