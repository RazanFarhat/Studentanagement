
using ConsoleApp1.Data;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static string dataFolder = "Data";
    static string jsonPath = Path.Combine(dataFolder, "students.json");
    static List<Student> students = new List<Student>();

    static void ImportCSV()
    {
        Console.Write("Enter CSV file path: ");
        string path = Console.ReadLine();

        if (!File.Exists(path))
        {
            Console.WriteLine("File not found!");
            return;
        }

        
        var lines = File.ReadAllLines(path).Skip(1);

        int addedCount = 0;

        foreach (var line in lines)
        {
            var parts = line.Split(',');

            int id = int.Parse(parts[0]);
            string name = parts[1];
            double mark = double.Parse(parts[2]);

            
            if (!students.Any(s => s.Id == id))
            {
                students.Add(new Student
                {
                    Id = id,
                    Name = name,
                    Mark = mark
                });
                addedCount++;
            }
        }

        Console.WriteLine($"{addedCount} student(s) imported successfully!");
    }
    static void SaveStudents()
    {
        string json = JsonConvert.SerializeObject(students, Formatting.Indented);
        File.WriteAllText(jsonPath, json);
    }
    static void AddStudent()
    {
        Console.Write("Enter Id: ");
        int id = int.Parse(Console.ReadLine());

        
        if (students.Any(s => s.Id == id))
        {
            Console.WriteLine("Student with this Id already exists!");
            return;
        }

        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Mark: ");
        double mark = double.Parse(Console.ReadLine());

        
        Student newStudent = new Student
        {
            Id = id,
            Name = name,
            Mark = mark
        };

        
        students.Add(newStudent);

        
        SaveStudents();

        Console.WriteLine("Student added successfully!");
    }
    static void ReadStudent()
    {
        Console.Write("Enter Student Id: ");
        int id = int.Parse(Console.ReadLine());

        Student student = students.FirstOrDefault(s => s.Id == id);

        if (student == null)
        {
            Console.WriteLine("Student not found!");
        }
        else
        {
            Console.WriteLine($"Id: {student.Id}");
            Console.WriteLine($"Name: {student.Name}");
            Console.WriteLine($"Mark: {student.Mark}");
        }
    }
    static void EditStudentMark()
    {
        Console.Write("Enter Student Id: ");
        int id = int.Parse(Console.ReadLine());

        Student student = students.FirstOrDefault(s => s.Id == id);

        if (student == null)
        {
            Console.WriteLine("Student not found!");
            return;
        }

        Console.Write($"Current Mark: {student.Mark}. Enter new Mark: ");
        student.Mark = double.Parse(Console.ReadLine());

        SaveStudents(); 


        Console.WriteLine("Student mark updated successfully!");
    }
    static void DeleteStudent()
    {
        Console.Write("Enter Student Id: ");
        int id = int.Parse(Console.ReadLine());

        Student student = students.FirstOrDefault(s => s.Id == id);

        if (student == null)
        {
            Console.WriteLine("Student not found!");
            return;
        }

        students.Remove(student);
        SaveStudents(); 

        Console.WriteLine("Student deleted successfully!");
    }
    static void ViewAllStudents()
    {
        if (students.Count == 0)
        {
            Console.WriteLine("No students to display.");
            return;
        }

        Console.WriteLine("\n=== All Students ===");
        foreach (var student in students)
        {
            Console.WriteLine($"Id: {student.Id}, Name: {student.Name}, Mark: {student.Mark}");
        }
    }
    static void ViewStudentsByMark()
    {
        Console.Write("Do you want to see students (A)bove or (B)elow a mark? ");
        string choice = Console.ReadLine().ToUpper();

        Console.Write("Enter the mark: ");
        double mark = double.Parse(Console.ReadLine());

        IEnumerable<Student> filtered;

        if (choice == "A")
        {
            filtered = students.Where(s => s.Mark > mark);
        }
        else if (choice == "B")
        {
            filtered = students.Where(s => s.Mark < mark);
        }
        else
        {
            Console.WriteLine("Invalid choice.");
            return;
        }

        if (!filtered.Any())
        {
            Console.WriteLine("No students found for this condition.");
            return;
        }

        Console.WriteLine("\n=== Filtered Students ===");
        foreach (var student in filtered)
        {
            Console.WriteLine($"Id: {student.Id}, Name: {student.Name}, Mark: {student.Mark}");
        }
    }

        static void Main()
    {
        Directory.CreateDirectory(dataFolder);

        if (File.Exists(jsonPath))
        {
            string json = File.ReadAllText(jsonPath);
            students = JsonConvert.DeserializeObject<List<Student>>(json)
                       ?? new List<Student>();
        }
        while (true)
        {
            Console.WriteLine("\n==== Student Management System ====");
            Console.WriteLine("1. Import CSV");
            Console.WriteLine("2. Add Student");
            Console.WriteLine("3. Read Student by Id");
            Console.WriteLine("4. Edit Student Mark");
            Console.WriteLine("5. Delete Student");
            Console.WriteLine("6. View All Students");
            Console.WriteLine("7. View Students by Mark Condition");
            Console.WriteLine("8. Exit");
            Console.Write("Choose an option: ");
            string choice = Console.ReadLine();
            if (choice == "8")
                break;
            if (choice == "1")
            {
                ImportCSV();
                SaveStudents();
            }
            if (choice == "2")
            {
                AddStudent();
            }


        }

        Console.WriteLine("Program started successfully");
    }
     
}

