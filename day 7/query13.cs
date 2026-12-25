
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

        // Query 13 - Grouping Data
        var groupingResults = studentService.GroupingData();

        Console.WriteLine("\nQuery 13 - Grouping Data:");

        foreach (var group in groupingResults)
        {
            Console.WriteLine(
                $"Department: {group.Department}, " +
                $"Student Count: {group.StudentCount}, " +
                $"Average GPA: {group.AverageGPA}"
            );
        }
    }
}

public class StudentService
{
    // DTO Records
    public record Student(int Id, string Name, string Department, int Age, double GPA);

    public record CourseEnrollment(int StudentId, string CourseName);

    // Query 13 result DTO
    public record StudentGroupingData(
        string Department,
        int StudentCount,
        decimal AverageGPA
    );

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

        return students
            .Where(s => s.Department == "CS")
            .ToList();
    }

    /// <summary>
    /// Query 13 - Grouping Data (GroupBy)
    /// Goal: Group students by department and calculate
    /// the average GPA per department.
    /// </summary>
    /// <returns>List of grouped student data</returns>
    public List<StudentGroupingData> GroupingData()
    {
        var students = GetStudents();

        return [.. students
            .GroupBy(s => s.Department)
            .Select(group => new StudentGroupingData(
                group.Key,
                group.Count(),
                // Convert.ToDecimal(
                //     Math.Round(group.Average(s => s.GPA), 2)
                // )
                (decimal)Math.Round(group.Average(s => s.GPA), 2)
            ))];
    }
}
