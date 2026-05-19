
using University_Management_System_ConsoleApp.Entities;
using University_Management_System_ConsoleApp.Helpers;


Console.WriteLine("Wellcome to University Management System");

List<Student> students = new List<Student>();
List<Teacher> teachers = new List<Teacher>();
List<Administrator> administrators = new List<Administrator>();

GenerateSampleDataHelper.GenerateSampleData(out students, out teachers, out administrators);

Administrator user = administrators[4];


while (true)
{
    Console.WriteLine("\nPlease select an option:");
    Console.WriteLine("1. Display all students");
    Console.WriteLine("2. Display all teachers");
    Console.WriteLine("3. Display all administrators");
    Console.WriteLine("4. Display university statistics");
    Console.WriteLine("5. Change student status");
    Console.WriteLine("6. Activate all student status");
    Console.WriteLine("7. Exit");
    string choice = Console.ReadLine();
    Console.Clear();
    switch (choice)
    {
        case "1":
            foreach (var student in students)
            {
                student.DisplayStudentInfo();
                Console.WriteLine();
            }
            break;
        case "2":
            foreach (var teacher in teachers)
            {
                teacher.DisplayTeacherInfo();
                Console.WriteLine();
            }
            break;
        case "3":
            foreach (var admin in administrators)
            {
                admin.DisplayAdminInfo();
                Console.WriteLine();
            }
            break;
        case "4":
            StatisticsHelper.DisplayStatistics(students, teachers, administrators);
            break;
        case "5":
            Console.WriteLine("Enter the student ID to change status:");
            string studentId = Console.ReadLine();
            Student studentToChange = students.FirstOrDefault(s => s.id == studentId);
            if (studentToChange != null)
            {
                Console.WriteLine($"Current status of {studentToChange.FullName()}: {studentToChange.isActive}");
                Console.WriteLine("Enter new status (true/false):");
                bool newStatus;
                if (bool.TryParse(Console.ReadLine(), out newStatus))
                {
                    user.GrantAccess(user, studentToChange, newStatus);
                }
                else
                {
                    Console.WriteLine("Invalid input for status. Please enter true or false.");
                }
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
            break;
        case "6":
            foreach (var student in students)
            {
                user.GrantAccess(user, student, true);
            }
            Console.WriteLine("All students have been activated.");
            break;
        case "7":
            Console.Clear();
            Console.WriteLine("Exiting the program. Goodbye!");
            return;
        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }
}

