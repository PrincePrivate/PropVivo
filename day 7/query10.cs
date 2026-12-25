
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        var studentService = new StudentService();

        // Query 1 - Filtering CS Department Students
        var filteredStudents = studentService.FilterData();

        Console.WriteLine("CS Department Students:");

        foreach (var student in filteredStudents)
        {
            Console.WriteLine(
                $"{student.Id} - {student.Name} - {student.Department} - {student.Age} - {student.GPA}"
            );
        }

        // Query 10 - Checking Conditions (Any and All)
        var result = studentService.CheckingConditions();

        Console.WriteLine("\nQuery 10 - Checking Conditions:");

        Console.WriteLine(
            $"Any student failed (GPA < 7.0): {result.hasLowGpa}"
        );

        Console.WriteLine(
            $"All students are adults: {result.isAllAreAdults}"
        );
    }
}

public class StudentService
{
    // Record is a reference type introduced in C# 9.
    // It provides value-based equality and reduces boilerplate code.
    // Positional records automatically generate properties and constructors.

    // DTO (Data Transfer Object) records
    public record Student(int Id, string Name, string Department, int Age, double GPA);

    public record CourseEnrollment(int StudentId, string CourseName);

    // Returns all student records
    public List<Student> GetStudents()
    {
        return new List<Student>
        {
            new(1, "Aarav",  "CS",   20, 8.9),
            new(2, "Priya",  "CS",   21, 9.4),
            new(3, "Rohan",  "ECE",  22, 7.2),
            new(4, "Ananya", "MECH", 20, 8.1),
            new(5, "Vikram", "CS",   23, 6.5),
            new(6, "Neha",   "ECE",  21, 8.9),
            new(7, "Kabir",  "MECH", 22, 7.8)
        };
    }

    // Returns course enrollment records
    public List<CourseEnrollment> GetCourseEnrollments()
    {
        return new List<CourseEnrollment>
        {
            new(1, "Data Structures"),
            new(1, "Operating Systems"),
            new(2, "AI & ML"),
            new(3, "Digital Circuits"),
            new(6, "Embedded Systems")
        };
    }

    // Query 1 - Filters students belonging to CS department
    public List<Student> FilterData()
    {
        var students = GetStudents();

        var csStudents = students.Where(s => s.Department == "CS");

        return csStudents.ToList();
    }

    /// <summary>
    /// Query 10 - Checking Conditions (Any and All)
    /// Goal: Check if any student failed (GPA < 7.0)
    /// and whether all students are adults.
    /// </summary>
    /// <returns>Tuple values</returns>
    public (bool hasLowGpa, bool isAllAreAdults) CheckingConditions()
    {
        var students = GetStudents();

        bool hasLowGpa = students.Any(s => s.GPA < 7.0);

        bool isAllAreAdults = students.All(s => s.Age >= 18);

        return (hasLowGpa, isAllAreAdults);
    }
}
