using System;
using System.Collections.Generic;
using System.Text;

namespace University_Management_System_ConsoleApp.Entities
{
    internal class Person
    {
        public string firstName;
        public string lastName;
        public int age;
        public string email;
        public string id;

        public Person(string firstName, string lastName, int age, string email, string id)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.age = age;
            this.email = email;
            this.id = id;
        }

        public string FullName()
        {
            return firstName + " " + lastName;
        }


        public void DisplayInfo()
        {
            Console.WriteLine("--------------------------------------------------------");
            Console.WriteLine($"ID: {id}");
            Console.WriteLine($"Name: {FullName()}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Email: {email}");

        }
    }
}
