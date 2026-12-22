// Day 5


// Project code review
// Backlogs for us - 
//      Not properly tested
//      validations missing in some methods
//      A global static variaable for attempts
//      Didn't store the details in a array
//      The variables weren't initialized default values
//      Dividing work more efficiently

// Boxing - process of converting a value type(like int, struct, bool)
// into a reference type(object or an interface it implements)
// The CLR wraps the value inside a System.Object and stores it on the managed heap

// Unboxing - reverse of boxing - extracting the value type from the object
// requires explicit casting

using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

// int num = 123;
// object box = num;
// System.Console.WriteLine($"Boxed value : {box}");

// int unboxed = (int)box;
// System.Console.WriteLine($"Unboxed value : {unboxed}");

// int house_no = 34;
// string? FirstName = "Anshul";
// string? lastName = "Bhau";
// string? status = "In";
// int age = 21;
// string? purpose = "family function";

// object[] box = {house_no, FirstName, lastName, status, age, purpose};

// System.Console.WriteLine($"Boxed value : {box}");

// // int unboxed = (int)box;
// // System.Console.WriteLine($"Unboxed value : {unboxed}");
// foreach(var item in box)
// {
//     System.Console.WriteLine(item);
// }
