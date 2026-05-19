using System;
using System.Collections.Generic;
using System.Text;

namespace University_Management_System_ConsoleApp.Entities
{
    internal class Administrator : Person
    {
        public string position;
        public string department;
        public int accessLevel;

        public Administrator(string firstName, string lastName, int age, string email, string id,
                                string position, string department, int accessLevel) : 
                                    base(firstName, lastName, age, email, id)
        {
            this.position = position;
            this.department = department;
            this.accessLevel = accessLevel;
        }

        public void DisplayAdminInfo()
        {
            DisplayInfo();
            Console.WriteLine($"Position: {position}");
            Console.WriteLine($"Department: {department}");
            Console.WriteLine($"Access Level: {accessLevel}");
        }

        public void GrantAccess(Administrator admin, Student student, bool status)
        {
            if (admin.accessLevel >= 3)
            {
                student.isActive = status;
                Console.WriteLine($"{admin.FullName()} has changed {student.FullName()}'s status to {status}");
            }
            else
            {
                Console.WriteLine($"{admin.FullName()} does not have access to change student isActive status");
            }
        }


    }
}
