
using System;
using System.Collections.Generic;
using System.Linq;

// ======================================================
// MAIN PROGRAM
// ======================================================

class Program
{
    // NOTE:
    // Main() is the entry point of a C# console application.
    // Program execution starts from this method.

    static void Main()
    {
        // STEP 1:
        // Create an object of StudentService class.
        //
        // NOTE:
        // StudentService contains the business logic related
        // to retrieving and filtering student information.

        var studentService = new StudentService();


        // STEP 2:
        // Call FilterData() method using the service object.
        //
        // NOTE:
        // FilterData() returns only students whose Department
        // is equal to "CS".
        //
        // The result is stored in filteredStudents.

        var filteredStudents = studentService.FilterData();


        // STEP 3:
        // Display the heading on the console.

        Console.WriteLine("CS Department Students:");


        // STEP 4:
        // Use foreach to iterate through the filtered student list.
        //
        // NOTE:
        // foreach accesses each student object one by one.
        // In every iteration, the current student is stored
        // inside the variable 'student'.

        foreach (var student in filteredStudents)
        {
            // STEP 5:
            // Print the properties of each student.
            //
            // NOTE:
            // $ before a string enables String Interpolation.
            // It allows us to directly insert variable values
            // inside a string using { }.

            Console.WriteLine(
                $"{student.Id} - {student.Name} - {student.Department} - {student.Age} - {student.GPA}"
            );
        }
    }
}


// ======================================================
// STUDENT SERVICE CLASS
// ======================================================

public class StudentService
{
    // NOTE:
    // A class is a blueprint for creating objects.
    //
    // StudentService is responsible for handling student data
    // and performing operations such as retrieving and filtering.


    // ==================================================
    // STEP 1: CREATE STUDENT RECORD
    // ==================================================

    // NOTE:
    // A record is a reference type introduced in C# 9.
    //
    // Records are useful for storing data.
    // They provide value-based equality by default.
    //
    // A positional record automatically generates:
    // 1. Constructor
    // 2. Properties
    // 3. Deconstruction support
    //
    // Here, Student is a DTO (Data Transfer Object).
    // It transfers student information between different
    // parts of an application.

    public record Student(
        int Id,
        string Name,
        string Department,
        int Age,
        double GPA
    );


    // NOTE:
    // CourseEnrollment is another DTO record.
    //
    // It stores which course is associated with which student.
    //
    // StudentId identifies the student.
    // CourseName stores the enrolled course name.

    public record CourseEnrollment(
        int StudentId,
        string CourseName
    );


    // ==================================================
    // STEP 2: GET ALL STUDENT RECORDS
    // ==================================================

    // NOTE:
    // This method returns a List of Student objects.
    //
    // List<Student> means:
    // A collection that can store multiple Student records.
    //
    // The return type is List<Student>, so the method
    // must return a list containing Student objects.

    public List<Student> GetStudents()
    {
        // Create and return a new list of students.

        return new List<Student>
        {
            // Each new() creates a Student record object.
            //
            // Parameter order:
            // Id, Name, Department, Age, GPA

            new(1, "Aarav",  "CS",   20, 8.9),
            new(2, "Priya",  "CS",   21, 9.4),
            new(3, "Rohan",  "ECE",  22, 7.2),
            new(4, "Ananya", "MECH", 20, 8.1),
            new(5, "Vikram", "CS",   23, 6.5),
            new(6, "Neha",   "ECE",  21, 8.9),
            new(7, "Kabir",  "MECH", 22, 7.8)
        };
    }


    // ==================================================
    // STEP 3: GET COURSE ENROLLMENT RECORDS
    // ==================================================

    // NOTE:
    // This method returns a list of CourseEnrollment objects.
    //
    // It contains student-course relationships.
    //
    // For example:
    // StudentId = 1 is enrolled in Data Structures
    // StudentId = 1 is also enrolled in Operating Systems.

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


    // ==================================================
    // STEP 4: FILTER STUDENTS USING LINQ
    // ==================================================

    // NOTE:
    // This method filters students based on their department.
    //
    // Return type:
    // List<Student>
    //
    // This means the method returns only the student records
    // that satisfy our filtering condition.

    public List<Student> FilterData()
    {
        // STEP 4.1:
        // Call GetStudents() to retrieve all student records.
        //
        // NOTE:
        // GetStudents() returns 7 student records.
        //
        // We store those records inside the students variable.

        var students = GetStudents();


        // STEP 4.2:
        // Use LINQ Where() method to filter students.
        //
        // NOTE:
        // Where() is a LINQ extension method.
        //
        // It checks every student against the given condition.
        //
        // s represents the current student.
        //
        // s.Department accesses the Department property.
        //
        // == "CS" checks whether the department is CS.
        //
        // The result is IEnumerable<Student>.
        //
        // IMPORTANT:
        // Where() uses deferred execution.
        // The filtering is performed when the result is enumerated.

        var csStudents = students.Where(
            s => s.Department == "CS"
        );


        // STEP 4.3:
        // Convert IEnumerable<Student> into List<Student>.
        //
        // NOTE:
        // ToList() executes the LINQ query and creates
        // a new List containing the matching students.
        //
        // We use ToList() because our method return type
        // is List<Student>.

        return csStudents.ToList();
    }
} 
