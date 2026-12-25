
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

        // Query 15 - Flattening Nested Collections (SelectMany)
        var skills = studentService.FlattingNestedCollections();

        Console.WriteLine("\nQuery 15 - Flattening Nested Collections:");

        foreach (var skill in skills)
        {
            Console.WriteLine(skill);
        }
    }
}

public class StudentService
{
    // DTO Records
    public record Student(int Id, string Name, string Department, int Age, double GPA);

    public record CourseEnrollment(int StudentId, string CourseName);

    // Query 14 Result DTO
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

    // Query 1 - Filtering CS Department Students
    public List<Student> FilterData()
    {
        var students = GetStudents();

        return students
            .Where(s => s.Department == "CS")
            .ToList();
    }

    // Query 14 - Inner Join
    public List<StudentCourse> InnerJoin()
    {
        var students = GetStudents();
        var enrollments = GetCourseEnrollments();

        return
        [
            .. students.Join(
                enrollments,
                student => student.Id,
                enrollment => enrollment.StudentId,
                (student, enrollment) =>
                    new StudentCourse(student.Name, enrollment.CourseName)
            )
        ];
    }

    /// <summary>
    /// Query 15 - Flattening Nested Collections (SelectMany)
    /// Goal: Flatten student skills into a single list
    /// and remove duplicate skills.
    /// </summary>
    /// <returns>List of unique strings</returns>
    public List<string> FlattingNestedCollections()
    {
        var studentSkills = new List<(string Name, List<string> Skills)>
        {
            ("Aarav", new() { "C#", "SQL" }),
            ("Priya", new() { "Python", "C#", "Docker" })
        };

        return
        [
            .. studentSkills
                .SelectMany(s => s.Skills)
                .Distinct()
        ];
    }
}
