
using System;
using System.Collections.Generic;
using System.Linq;

public class Program
{
    static void Main()
    {
        var studentService = new StudentService();

        // Query 1 - Filter
        // Goal: Find all Computer Science students.
        var csStudents = studentService.FilterData();

        // Query 2 - Pagination
        // Goal: Skip the top student and get the next 2 students.
        var paginatedStudents = studentService.Pagination();

        foreach (var student in paginatedStudents)
        {
            Console.WriteLine(
                $"{student.Name} | {student.Department} | GPA: {student.GPA}");
        }
    }
}

public class StudentService
{
    public record Student(int Id, string Name, string Department, int Age, double GPA);

    public record CourseEnrollment(int StudentId, string CourseName);

    public List<Student> GetStudents()
    {
        return
        [
            new(1, "Aarav",   "CS",   20, 8.9),
            new(2, "Priya",   "CS",   21, 9.4),
            new(3, "Rohan",   "ECE",  22, 7.2),
            new(4, "Ananya",  "MECH", 20, 8.1),
            new(5, "Vikram",  "CS",   23, 6.5),
            new(6, "Neha",    "ECE",  21, 8.9),
            new(7, "Kabir",   "MECH", 22, 7.8)
        ];
    }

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

    // Query 1 - Filtering
    // Goal: Find all Computer Science students.
    public List<Student> FilterData()
    {
        var students = GetStudents();

        var csStudents = students
            .Where(s => s.Department == "CS");

        return csStudents.ToList();
    }
//skip and take
    /// <summary>
    /// Query 2 - Pagination
    /// Sort students by GPA descending,
    /// skip the first student and take the next two.
    /// </summary>
    /// <returns>List of students</returns>
    ///
   
   
   
   
    public List<Student> Pagination()



     /// <summary>
    /// Query 8 - Safe Single Item Lookup - FirstOrDefault
    /// Goal: Find the first student in the "CIVIL" department without crashing if none exists.
    /// </summary>
    /// <returns>List of student</returns>
    public Student? SafeSingleTimeRetrival()
    {
        // Returns null instead of throwing InvalidOperationException (unlike .First())
        return students.FirstOrDefault<Student>(
            s => s.Department == "CIVIL");
    }
}




//  /// <summary>
//     /// Query 8 - Safe Single Item Lookup - FirstOrDefault
//     /// Goal: Find the first student in the "CIVIL" department without crashing if none exists.
//     /// </summary>
//     /// <returns>List of student</returns>
//     public Student? SafeSingleTimeRetrival()
//     {
//         // Returns null instead of throwing InvalidOperationException (unlike .First())
//         return students.FirstOrDefault<Student>(
//             s => s.Department == "CIVIL");
//     }



///  qury 9 - Safe Single Item Lookup - SingleOrDefault
    /// Goal: Find the single student in the "CIVIL" department without crashing if none exists.
    /// </summary>
    /// <returns>List of student</returns>
//     public Student? SafeSingleTimeRetrival2()
//     {
//         // Returns null instead of throwing InvalidOperationException (unlike .Single())
//         return students.SingleOrDefault<Student>(
//             s => s.Department == "CIVIL");
//     }
// }


 /// Query 10 - Checking Conditions (Any and All)
    /// Goal: Check if any student failed (GPA < 7.0) and whether all students are adults.
    /// </summary>
    /// <returns>Tuple values</returns>
    // public (bool hasLowGpa, bool isAllAreAdults) CheckingConditions()
    // {
    //     bool hasLowGpa = students.Any(s => s.GPA < 7.0);        // true
    //     bool isAllAreAdults = students.All(s => s.Age >= 18);   // true

    //     return (hasLowGpa, isAllAreAdults);
    // }