using ConsoleApp1.Models;



OfflineStudent offlineStudent = new OfflineStudent(1, "John Doe", "C# Programming", 25, "Room 101");

OnlineStudent onlineStudent = new OnlineStudent(2, "Jane Smith", "Full-Stack", 22, "Zoom");

Course course = new Course("Full-Stack");

course.AddStudent(offlineStudent);
course.AddStudent(onlineStudent);

course.ShowStudents();
