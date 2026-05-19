using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Models
{
    internal class OnlineStudent : Student
    {
        public string platform;
        public int watchedLesson;
        public int totalLesson;

        public OnlineStudent(int id, string name, string courseName, int age, string platform) : base(id, name, courseName, age)
        {
            this.platform = platform;
        }

        public void Display()
        {
            Console.WriteLine($"Id: {id}, Name: {name}, CourseName: {courseName}, Age: {age}, Platform: {platform}");
        }

        public void TrackWatchedLesson(int watchedLesson)
        {
            if (watchedLesson == totalLesson)
            {
                Console.WriteLine("You have completed all the lessons.");

            }
            else if (watchedLesson > totalLesson)
            {
                Console.WriteLine("Invalid input. Watched lessons cannot exceed total lessons.");
            }
            else
            {
                Console.WriteLine($"You have watched {watchedLesson} out of {totalLesson} lessons.");
            }
        }
        public void JoinLesson()
        {
            Console.WriteLine("Joining the online lesson...");
        }
    }
}
