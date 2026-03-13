using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Midterm_Project
{
    class Subject
    {
        public string SubjectName { get; set; }
        public double Grade { get; set; }
    }

    class Student
    {
        public int StudentID { get; set; }

        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }

        public string BirthDate { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public string ContactNumber { get; set; }

        public string Course { get; set; }
        public int Year { get; set; }

        public List<Subject> Subjects { get; set; } = new List<Subject>();
    }

    class Program
    {
        static List<Student> students = new List<Student>();

        static string filePath = "C:\\Users\\Sy\\Desktop\\kirstysy";

        static void Main(string[] args)
        {
            LoadStudents();

            while (true)
            {
                Console.Clear();

                Console.WriteLine("╔══════════════════════════════╗");
                Console.WriteLine("║          Main Menu           ║");
                Console.WriteLine("╠══════════════════════════════╣");
                Console.WriteLine("║ 1. Register Student          ║");
                Console.WriteLine("║ 2. Enroll Student Subjects   ║");
                Console.WriteLine("║ 3. Enter Grades              ║");
                Console.WriteLine("║ 4. Show Grade by Student     ║");
                Console.WriteLine("║ 5. Exit                      ║");
                Console.WriteLine("╚══════════════════════════════╝");

                int choice = GetNumber("Enter choice: ");

                switch (choice)
                {
                    case 1:
                        RegisterStudent();
                        break;

                    case 2:
                        EnrollSubjects();
                        break;

                    case 3:
                        EnterGrades();
                        break;

                    case 4:
                        ShowStudentReport();
                        break;

                    case 5:
                        SaveStudents();
                        Console.WriteLine("Data saved. Exiting...");
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }

        static void RegisterStudent()
        {
            Console.Clear();
            Console.WriteLine("=== REGISTER STUDENT ===");

            Student s = new Student();

            s.StudentID = GetNumber("Student ID: ");

            s.FirstName = GetText("First Name: ");
            s.MiddleName = GetText("Middle Name: ");
            s.LastName = GetText("Last Name: ");

            Console.Write("Birthdate (YYYYY-MM-DD): ");
            s.BirthDate = Console.ReadLine();

            s.Age = GetNumber("Age: ");

            Console.Write("Address: ");
            s.Address = Console.ReadLine();

            Console.Write("Contact Number: ");
            s.ContactNumber = Console.ReadLine();

            s.Course = GetText("Course: ");
            s.Year = GetNumber("Year: ");

            students.Add(s);

            Console.WriteLine("Student Registered!");
        }

        static void EnrollSubjects()
        {
            Console.Clear();
            Console.WriteLine("=== ENROLL SUBJECTS ===");

            int id = GetNumber("Enter Student ID: ");

            Student s = students.Find(x => x.StudentID == id);

            if (s == null)
            {
                Console.WriteLine("Student not found.");
                return;
            }

            int count = GetNumber("How many subjects: ");

            for (int i = 0; i < count; i++)
            {
                Subject sub = new Subject();

                sub.SubjectName = GetText("Subject Name: ");
                sub.Grade = 0;

                s.Subjects.Add(sub);
            }

            Console.WriteLine("Subjects enrolled.");
        }

        static void EnterGrades()
        {
            Console.Clear();
            Console.WriteLine("=== ENTER GRADES ===");

            int id = GetNumber("Enter Student ID: ");

            Student s = students.Find(x => x.StudentID == id);

            if (s == null)
            {
                Console.WriteLine("Student not found.");
                return;
            }

            foreach (var sub in s.Subjects)
            {
                Console.Write($"Enter grade for {sub.SubjectName}: ");
                sub.Grade = double.Parse(Console.ReadLine());
            }

            Console.WriteLine("Grades saved.");
        }

        static void ShowStudentReport()
        {
            Console.Clear();
            Console.WriteLine("=== STUDENT REPORT ===");

            int id = GetNumber("Enter Student ID: ");

            Student s = students.Find(x => x.StudentID == id);

            if (s == null)
            {
                Console.WriteLine("Student not found.");
                return;
            }

            Console.WriteLine($"\n{s.LastName}, {s.FirstName}");
            Console.WriteLine($"{s.Course} - Year {s.Year}\n");

            foreach (var sub in s.Subjects)
            {
                Console.WriteLine($"{sub.SubjectName} : {sub.Grade}");
            }
        }

        static int GetNumber(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out int number))
                {
                    return number;
                }

                Console.WriteLine("Error: Numbers only!");
            }
        }

        static string GetText(string message)
        {
            while (true)
            {
                Console.Write(message);

                string input = Console.ReadLine();

                if (Regex.IsMatch(input, @"^[a-zA-Z\s]+$"))
                {
                    return input;
                }

                Console.WriteLine("Error: Letters only!");
            }
        }

        static void SaveStudents()
        {
            string json = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(filePath, json);
        }

        static void LoadStudents()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);

                students = JsonSerializer.Deserialize<List<Student>>(json);
            }
        }
    }
}