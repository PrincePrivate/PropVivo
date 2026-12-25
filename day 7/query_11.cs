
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

        Console.WriteLine("Query 1 - CS Department Students:");

        foreach (var student in filteredStudents)
        {
            Console.WriteLine(
                $"{student.Id} - {student.Name} - {student.Department} - {student.Age} - {student.GPA}"
            );
        }

        // Query 11 - Basic Aggregations
        var result = studentService.BasicAggregations();

        Console.WriteLine("\nQuery 11 - Basic Aggregations:");

        Console.WriteLine($"Total CS Students: {result.totalCsStudents}");

        Console.WriteLine($"Average GPA: {result.averageGpa:F2}");

        Console.WriteLine($"Highest GPA: {result.highestGpa}");
    }
}

public class StudentService
{
    // DTO Records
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

    // Query 1 - Filtering CS Department Students
    public List<Student> FilterData()
    {
        var students = GetStudents();

        var csStudents = students.Where(s => s.Department == "CS");

        return csStudents.ToList();
    }

    /// <summary>
    /// Query 11 - Basic Aggregations
    /// Count, Average and Max
    /// </summary>
    /// <returns>Tuple values</returns>
    public (int totalCsStudents, double averageGpa, double highestGpa) BasicAggregations()
    {
        var students = GetStudents();

        int csCount = students.Count(s => s.Department == "CS");

        double avgGpa = students.Average(s => s.GPA);

        double highestGpa = students.Max(s => s.GPA);

        return (csCount, avgGpa, highestGpa);
    }
}
