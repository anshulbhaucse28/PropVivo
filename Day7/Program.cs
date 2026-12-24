//#:property PublishAot=false
// Day 7

// using System.Text.Json;

// public class Program
// {
//     static void Main(string[] args)
//     {
//         var studentService = new StudentService();
//         // Query 7 - Paginantion
//         //var result = studentService.Paginantion();

//         // Query 8 - safe single time  retrieval
//         //var result = studentService.SafeSingleTimeRetrieval();

//         // Query 9 - Uniquw ID lookup
//         //var result = studentService.UniqueIDLookup();

//         // Query 10 - Checking Conditions(Any and All)
//         // Goal: Check if any student failed (GPA < 7.0) and whether all students are adults.
//         //var result = studentService.CheckingConditions();

//         // Query 11 - Basic Aggregation (Count, Average, Max, Min)
//         //var result = studentService.BasicAggregations();

//         //Query 12 - Remove Duplicates(Distinct / DistinctBy)
//         // Goal: List all unique departments offered.
//         //var result = studentService.RemoveDuplicates();

//         //Query 13 - Grouping Data(GroupBy)
//         // Goal: Group students by department and calculate the average GPA per department.
//         //var result = studentService.GroupingData();

//         //Query 14 - Innerjoin
//         //var result = studentService.InnerJoin();

//         // Query 15 - SelectMany
//         var result = studentService.FlattingNestedCollections();


  

//     }
// }

// public class StudentService
// {
//     //In C#, a record is a special reference type (introduced in C# 9) 
//     // designed primarily for storing immutable data with built-in value-based equality.
//     // using a record saved us from writing 20+ lines of boilerplate class code just to 
//     // hold student data.

//     // Define a temp DTOs
//     public record Student(int Id, string Name, string Department, int Age, double GPA);
//     public record CourseEnrollment(int StudentId, string CourseName);
//     public record StudentGroupingData(string Department, int StudentCount, decimal AverageGPA);
//     public record StudentCourse(string StudentName, string CourseName);


//     public List<Student> GetStudents()
//     {
//         return new List<Student>
//         {
//             new(1, "Aarav",   "CS",   20, 8.9),
//             new(2, "Priya",   "CS",   21, 9.4),
//             new(3, "Rohan",   "ECE",  22, 7.2),
//             new(4, "Ananya",  "MECH", 20, 8.1),
//             new(5, "Vikram",  "CS",   23, 6.5),
//             new(6, "Neha",    "ECE",  21, 8.9),
//             new(7, "Kabir",   "MECH", 22, 7.8)
//         };
//     }


//     public List<CourseEnrollment> GetCourseEnrollments()
//     {
//         return new List<CourseEnrollment>
//         {
//             new(1, "Data Structures"),
//             new(1, "Operating Systems"),
//             new(2, "AI & ML"),
//             new(3, "Digital Circuits"),
//             new(6, "Embedded Systems")
//         };
//     }


//     /// Test summary
//     /// </summary>
//     /// <param name="firstNumber">Any number</param>
//     /// <returns>List of students</returns>
//     public List<Student> Pagination()
//     {
//         var students = GetStudents();
//         return [.. students.OrderByDescending(s => s.GPA)
//                        .Skip(1)
//                        .Take(2)];
//     }


//     public Student SingleRetrieval()
//     {
//         var students = new List<Student>(); // on empty

//         return students.First(s => s.Department == "CS");
//     }

//     public Student? SingleSafeTimeRetrieval()
//     {
//         var students = GetStudents();
//         return students.FirstOrDefault(
//             s => s.Department == "CIVIL")
//         ;
//     }

//     public Student UniqueIDLookup()
//     {
//         var students = GetStudents();
//         return students.SingleOrDefault(s => s.Id == 2);
//     }


//     /// Query 10 - Checking Conditions (Any and All)
//     /// Goal: Check if any student failed (GPA < 7.0) and whether all students are adults.
//     /// </summary>
//     /// <returns>Tuple values</returns>
//     public (bool hasLowGpa, bool isAllAreAdults) CheckingConditions()
//     {
//         var students = GetStudents();
//         bool hasLowGpa = students.Any(s => s.GPA < 7.0);        // true
//         bool isAllAreAdults = students.All(s => s.Age >= 18);   // true

//         return (hasLowGpa, isAllAreAdults); // returns tuple 
//     }

//     /// <summary>
//     /// Query 11 - Basic Aggregations (Count, Average, Max, Min)
//     /// </summary>
//     /// <returns>Tuple values</returns>
//     public (int totalCsStudents, double averageGpa, double highestGpa) BasicAggregations()
//     {
//         var students = GetStudents();
//         int csCount = students.Count(s => s.Department == "CS");
//         double avgGpa = students.Average(s => s.GPA);
//         double highestGpa = students.Max(s => s.GPA);

//         return (csCount, avgGpa, highestGpa);
//     }

//     /// <summary>
//     /// Query 12 - Remove Duplicates (Distinct / DistinctBy)
//     /// Goal: List all unique departments offered.
//     /// </summary>
//     public List<string> RemoveDuplicates()
//     {
//         var students = GetStudents();
//         return [.. students.Select(s => s.Department).Distinct()];
//         // Or in modern .NET: 
//         // return students.DistinctBy(s => s.Department);       
//     }

//     /// <summary>
//     /// Query 13 - Grouping Data (GroupBy)
//     /// Goal: Group students by department and calculate the average GPA per department.
//     /// </summary>
//     /// <returns></returns>
//     public List<StudentGroupingData> GroupingData()
//     {
//         var students = GetStudents();
//         return [.. students.GroupBy(s => s.Department)
//                            .Select(group => new StudentGroupingData( //record
//                                 group.Key,
//                                 group.Count(),
//                                 Convert.ToDecimal(Math.Round(group.Average(s => s.GPA), 2))
//                            ))];
//     }


//     public List<StudentCourse> InnerJoin()
//     {
//         var students = GetStudents();
//         var enrollments = GetCourseEnrollments();
//         return [.. students.Join(
//                 enrollments,
//                 student => student.Id,
//                 enrollment => enrollment.StudentId,
//                 (student, enrollment) => new StudentCourse(student.Name, enrollment.CourseName))];
//     }

//     /// <summary>
//     /// Query 15 - Flattening Nested Collections (SelectMany)
//     /// </summary>
//     /// <returns>List of unique string</returns>
//     public List<string> FlattingNestedCollections()
//     {
//         var studentSkills = new List<(string Name, List<string> Skills)>
//         {
//             ("Aarav", new() { "C#", "SQL" }),
//             ("Priya", new() { "Python", "C#", "Docker" })
//         };

//         // Flattens List<List<string>> into IEnumerable<string> -> ["C#", "SQL", "Python", "Docker"]
//         return [.. studentSkills.SelectMany(s => s.Skills).Distinct()];
//     }
// }

// What happens when we do First() on a empty record/List ?? = InvalidOperationwException
// spread operator - ..

// Refactoring to SOLID - make the above code refactored based on of solid principles

// make a new branch and work on that 
// > HomeWorkPhase1 > Console application > refactor as per SOLID Principles


// thread - smallest unit of execution that can be scheduled by an OS within a system
// thread share process memeory


// Synchronous Programming - execution model in which operations are performed sewquentially, and calling the wait operation to complete before procedding 
// statements execute in sequence
// blocking operations hold the calling thread
// Each operation must return before subsquent statements excecute
// Long running opeartions cam reduce application operations

// Asynchronous Programming 
// operations can suspend and resume
// performs operations without blocking the calling thread during async operations
// improves application responsiveness
// Commonly used for API calls, database operations, and file handling
// useful for long running I/O operations
// supports scalable application design
// Does not automatically create new threads

// Async/Await does not automatically create a new thread

// Task
// repersents an async opearation that does not return anything
// public async Task ProcessAsync()
// {
//     await Task.Delay(1000);
// }

// // Task<T>
// // represents an async operaton that returns a value of type T
// public async Task<string> GetNameAsync()
// {
//     await Task.Delay(1000);
//     return "Aarav";
// }

// without await = Recieves the Task object rather than the completed result
// with await - waits asynchronously and receievs the opeations result

// How async and await work internally - 
// compiler transforms the method into a state machine
// mehod starts exceuting
// it reaches an await statement
// if awaited operation is incomplete, the method suspends
// the calling thread becomes available for the other work
// when the operation completes, the method resumes
// the remaining statements excecute

// Common Mistakes - 
// using .Result or .Wait() to synchronously block on async operations
// foregetting to use await when an opeartion must complete first
// using async void for methods that are not event handlers
// assuming async automatically created a new thread
// starting async operations without managing cpmpletetion or exceptions

// Best Practices - 
// use async and await consistently with async operations
// prefer Task and Task<T> as return types
// use meaningful method names ending in Async
// Avoid unnecessry asynchronous methods
// use Async for I/O bound

// Application - API communication, Database Queries, File Operations, Cloud Service Communication, Network requests




// JSON (JavaScript Object Notation)
// A lightweight data interchange format
// Used to exchange structured information between applications
// Commonly used in REST APIs and web Applications

// uses key value pairs to represent data
// language independent
// Compact
// Supports nested objects and arrays

// sending data between frontend and backend
// exchng data between different systems

// Json object : 
// stores data as key value pairs
// enclosed within curly brackets

// json array :
// stores an ordered collection of values
// []

// data type - 
// string - enclosed in " "
// number - interger
// bool - logival value
// null - represents no value
// object - collection of key-value pairs
// array - ordered collection of values

// no comments, no trailling commas, object keys must be in double quotes

// XML 

// Serialization - coverting an object or data structure into a format that can be stored or transmitted
// JSON serialization coverts an object into a formatted string

// Deserialization - converting a serialized data back to an object or data structure that an application can use 
// JSON deserialization converts into an object of a specified type 

// Parser error / Serialization Error

// serialize
// string json = JsonSerializer.Serialize(student);
// deserialize
// Student? result = JsonSerializer.Deserialize(json);

//JsonDocument - provides way to inspect Json data
// JsonElement - represents an individual JSON value
// JsonSerializerOptions - configures serialization behaviour

// NewtonSoft- package for serialization and deserialization of JSON
