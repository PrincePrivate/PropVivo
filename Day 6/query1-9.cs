
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        var studentService = new StudentService();

        // QUERY 1 - Filtering
        Console.WriteLine("\nQUERY 1 - FILTERING");

        var q1 = studentService.FilterData();

        foreach (var s in q1)
            Console.WriteLine($"{s.Id} - {s.Name} - {s.Department}");


        // QUERY 2 - Multiple Condition Filtering
        Console.WriteLine("\nQUERY 2 - MULTIPLE FILTERING");

        var q2 = studentService.FilterMultipleConditions();

        foreach (var s in q2)
            Console.WriteLine($"{s.Name} - GPA: {s.GPA}");


        // QUERY 3 - Projection (Select)
        Console.WriteLine("\nQUERY 3 - PROJECTION");

        var q3 = studentService.GetStudentNames();

        foreach (var name in q3)
            Console.WriteLine(name);


        // QUERY 4 - Anonymous Types
        Console.WriteLine("\nQUERY 4 - ANONYMOUS TYPES");

        var q4 = studentService.GetStudentSummaries();

        foreach (var item in q4)
            Console.WriteLine(item);


        // QUERY 5 - Sorting
        Console.WriteLine("\nQUERY 5 - SORTING");

        var q5 = studentService.SortStudents();

        foreach (var s in q5)
            Console.WriteLine($"{s.Name} - GPA: {s.GPA}");


        // QUERY 6 - Multi-level Sorting
        Console.WriteLine("\nQUERY 6 - MULTI LEVEL SORTING");

        var q6 = studentService.MultiLevelSorting();

        foreach (var s in q6)
            Console.WriteLine($"{s.Department} - {s.Name} - GPA: {s.GPA}");


        // QUERY 7 - Pagination
        Console.WriteLine("\nQUERY 7 - PAGINATION");

        var q7 = studentService.Pagination();

        foreach (var s in q7)
            Console.WriteLine($"{s.Name} - GPA: {s.GPA}");


        // QUERY 8 - FirstOrDefault
        Console.WriteLine("\nQUERY 8 - FIRST OR DEFAULT");

        var q8 = studentService.SafeItemLookup();

        Console.WriteLine(q8 != null
            ? $"{q8.Name} - {q8.Department}"
            : "Student not found");


        // QUERY 9 - SingleOrDefault
        Console.WriteLine("\nQUERY 9 - SINGLE OR DEFAULT");

        var q9 = studentService.SingleItemLookup();

        Console.WriteLine(q9 != null
            ? $"{q9.Name} - {q9.Department}"
            : "Student not found");
    }
}


public class StudentService
{
    // ==========================================
    // DTO RECORDS
    // ==========================================

    public record Student(
        int Id,
        string Name,
        string Department,
        int Age,
        double GPA
    );

    public record CourseEnrollment(
        int StudentId,
        string CourseName
    );


    // ==========================================
    // COMMON STUDENT DATA
    // ==========================================

    /// <summary>
    /// Returns all student records.
    /// </summary>
    /// <returns>List of students</returns>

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


    /// <summary>
    /// Returns course enrollment records.
    /// </summary>
    /// <returns>List of course enrollments</returns>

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


    // ==========================================
    // QUERY 1 - FILTERING (Where)
    // Goal: Find all Computer Science students.
    // ==========================================

    /// <summary>
    /// Filters students belonging to CS department.
    /// </summary>
    /// <returns>List of CS students</returns>

    public List<Student> FilterData()
    {
        var students = GetStudents();

        var csStudents = students.Where(s => s.Department == "CS");

        return csStudents.ToList();
    }


    // ==========================================
    // QUERY 2 - MULTIPLE CONDITION FILTERING
    // Goal: Find CS students with GPA > 8.5.
    // ==========================================

    /// <summary>
    /// Filters students using multiple conditions.
    /// </summary>
    /// <returns>List of matching students</returns>

    public List<Student> FilterMultipleConditions()
    {
        var students = GetStudents();

        return students
            .Where(s => s.Department == "CS" && s.GPA > 8.5)
            .ToList();
    }


    // ==========================================
    // QUERY 3 - PROJECTION (Select)
    // Goal: Get only student names.
    // ==========================================

    /// <summary>
    /// Selects only student names from the collection.
    /// </summary>
    /// <returns>List of student names</returns>

    public List<string> GetStudentNames()
    {
        var students = GetStudents();

        return students
            .Select(s => s.Name)
            .ToList();
    }


    // ==========================================
    // QUERY 4 - ANONYMOUS TYPES
    // Goal: Get student name and honors status.
    // ==========================================

    /// <summary>
    /// Creates anonymous objects containing
    /// uppercase name and honors eligibility.
    /// </summary>
    /// <returns>List of anonymous objects</returns>

    public List<object> GetStudentSummaries()
    {
        var students = GetStudents();

        return students
            .Select(s => (object)new
            {
                FullName = s.Name.ToUpper(),
                IsHonors = s.GPA >= 8.5
            })
            .ToList();
    }


    // ==========================================
    // QUERY 5 - SORTING (OrderBy)
    // Goal: Sort students by GPA descending.
    // ==========================================

    /// <summary>
    /// Sorts students by GPA from highest to lowest.
    /// </summary>
    /// <returns>Sorted student list</returns>

    public List<Student> SortStudents()
    {
        var students = GetStudents();

        return students
            .OrderByDescending(s => s.GPA)
            .ToList();
    }


    // ==========================================
    // QUERY 6 - MULTI LEVEL SORTING
    // Goal: Department ascending, GPA descending.
    // ==========================================

    /// <summary>
    /// Sorts students by department and then GPA.
    /// </summary>
    /// <returns>Multi-level sorted student list</returns>

    public List<Student> MultiLevelSorting()
    {
        var students = GetStudents();

        return students
            .OrderBy(s => s.Department)
            .ThenByDescending(s => s.GPA)
            .ToList();
    }


    // ==========================================
    // QUERY 7 - PAGINATION
    // Goal: Skip first student and take next two.
    // ==========================================

    /// <summary>
    /// Sorts students by GPA, skips one student
    /// and returns the next two students.
    /// </summary>
    /// <returns>Paginated student list</returns>

    public List<Student> Pagination()
    {
        var students = GetStudents();

        return students
            .OrderByDescending(s => s.GPA)
            .Skip(1)
            .Take(2)
            .ToList();
    }


    // ==========================================
    // QUERY 8 - FIRST OR DEFAULT
    // Goal: Find the first CS student safely.
    // ==========================================

    /// <summary>
    /// Returns the first matching CS student.
    /// Returns null if no student matches.
    /// </summary>
    /// <returns>First matching student or null</returns>

    public Student? SafeItemLookup()
    {
        var students = GetStudents();

        return students
            .FirstOrDefault(s => s.Department == "CS");
    }


    // ==========================================
    // QUERY 9 - SINGLE OR DEFAULT
    // Goal: Find exactly one student with ID 3.
    // ==========================================

    /// <summary>
    /// Returns the only student matching ID 3.
    /// Returns null if no student matches.
    /// Throws an exception if multiple students match.
    /// </summary>
    /// <returns>Single matching student or null</returns>

    public Student? SingleItemLookup()
    {
        var students = GetStudents();

        return students
            .SingleOrDefault(s => s.Id == 3);
    }
}
