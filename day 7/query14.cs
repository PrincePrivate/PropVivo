
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        var studentService = new StudentService();

        // Query 14 - Inner Join
        var joinResults = studentService.InnerJoin();

        Console.WriteLine("Query 14 - Inner Join:");

        foreach (var item in joinResults)
        {
            Console.WriteLine(
                $"Student Name: {item.StudentName}, Course Name: {item.CourseName}"
            );
        }
    }
}

public class StudentService
{
    // DTO Records
    public record Student(int Id, string Name, string Department, int Age, double GPA);

    public record CourseEnrollment(int StudentId, string CourseName);

    // Query 14 result DTO
    public record StudentCourse(string StudentName, string CourseName);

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

    /// <summary>
    /// Query 14 - Inner Join (Join)
    /// Goal: Join students with their course enrollments.
    /// </summary>
    /// <returns>List of student and course details</returns>
    public List<StudentCourse> InnerJoin()
    {
        var students = GetStudents();

        var enrollments = GetCourseEnrollments();

        return [.. students.Join(
            enrollments,
            student => student.Id,
            enrollment => enrollment.StudentId,
            (student, enrollment) =>
                new StudentCourse(student.Name, enrollment.CourseName)
        )];
    }
}
