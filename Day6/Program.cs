//  Day 6

using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
using System.Linq.Expressions;
using System.Reflection.Metadata;
using System.Security.AccessControl;

//  Exception Handling

//Error is compile time - syntax mistakes or type mismatches caught before program runs

//Exception(Runtime errors) are unexpected situations that disrupt normal execution or might break a module or even break entire application
//DivideByZeroException 

//System.Exception - every C# exception is inherited from this class and the System namespace

// Key properties of exception class are -  
//  Message - string thet represents the summary of error
//  stackTrace - a stack trace in C# is a snapshot of the active call stack - the ordered chain of method calls - 
//              the exact moment when an exception is thrown, is exposed via Exception.StackTrace
// It reads the most recent call(where the failure happened) down to the entry point (such as Main)

//  InnerException - is a wrapped, earlier exception stored in Exception.InnerException when a catch block throws
//                      a new exceptionto add context without losing the original failure

//Eg of innner exception, it forms a linked chain form 

//try
//{
//    int.Parse("abc"); // throws FormatException (root cause)
//}
//catch(FormatException ex)
//{
//    throw new InvalidOperationException("Failed to load user age", ex);
//}

//Heirarchy of a program - 
//Assembly
//  namespace
//      classes
//          methods

/*

class Program
{
    static void Main(string[] args)
    {
        try
        {
            //logic goees here
        }
        catch(Exception ex)
        {
                //Exception logging code goes here
        )
         finally
        {
            //always executes, whether an exception occured or not 
            //cleaning up code goes here
        }
    }
}

*/

//take awways - 
// Specificity Order : CatchBlock are evaluated top to bottom. Always place most specific execeptions first and general ones last 
// The finally guarantee : Emphasizes that the finally runs even if a return statement is hit inside the try or catch

//Throwing  and Rethrowing the exceptions

//throw new Exception()... used when a method cannot fulfill its contract

//Rethrowing = (throw; vs throw ex;): {Crucial distinction for debugging}
//throw; preserves the original stack trace, pointing to the exact line werer the error originated
//throw ex; resets the stack trace to the current line, hiding the root cause


//Custom Exceptions: Inherit from Exception and provide standard constructors

//Exception filters (when): Allow catcing an exception based on filters (conditionals)

//Best Practices and Anti Patterns :-
//Do's - 
//Use TryParse for expected failures
//Catch onyly exceporions u can handle or meaningfully log/wrap
//Use using declarations to manage unmanaged resources cleanly

//Don'ts - 
//Use exceptions for normal contrl flow
//swallow exceptions with empty cathc() block
//rely solely on finally when IDisposable is available

//Generics
//allow to design classes, interfaces, and  methods with a placeholder for the data type, enabling type safety and code reuse without performance overhead
// reduces code duplication
// object trap(boxing and unboxing errors): using object to store anything leads to perfromance hits and InvalidCastException crashes at runtime if someone accidentally puts a string into a list meant for ints

//<T> (type parameter) placeholder as a parameter for data types
// Ex - List<T>, Dictionary<TKey, TValue>

// Generic Constraints - Tell the compiler what capabilities T must have
//1. where T : class - T must be a refernece type (Caching ot null checking logic)
//2. where T : struct - T must be a value type (Math or numberic utilities)
//3. where T : new() - T must have a public parameter less constructor (factory methods {return new T();}
//4. where T : IComparable<T> - T must implement a specific interface (Generic sorting or FindMax<T>(T a, T b))

//using System;
//namespace Generics
//{
//    public class Program
//    {
//        static void Main()
//        {
//            // Usage
//            var intStore = new DataStore<int>();
//            intStore.Save(42); // Compile-time type safety!

//        }
//    }

//    // Generic Class Example
//    public class DataStore<T> where T : new()
//    {
//            private T _data;

//            public void Save(T item) => _data = item;
//            public T Load() => _data;
//    }


//    public class GenericsTest : DataStore<string>
//    {
//            public GenericsTest()
//            {

//            }
//        }
//}

// LINQ - Language Intergrated Query
// uniform syntax in C# to query different data sources(In Memroy list, SQL database, XML, JSON) with full compile time safety and IntelliSense

// Syntaxes - 

// Method Syntax : Uses extension methods and lambda expressions
// students.Where(s => s.Marks > 80);

// Query Syntax : Looks like SQL query statements
// var results = (from s in students where s.Marks > 80
//                  select s);

// Deferred vs Immediate Execution

// Deffered = Where, Select, OrderBy do not run/execute when define it.
// They build a query pipeline that executes only when you iterate over it (foreach)

// Immediate = 
// Methods like .ToList(), Count(), and .First() force the query to execute immediately 

// LINQ providers  = (Categories) 

// In-Memory Providers (IEnumerable<T>)
// Directly execute C# delegates directly inside the RAM
// LINQ to Objects : Queries standard .NET collections (List<T>, arrays, dictionaries)
// LINQ to XML : Queries in memory XML trees (XDocument, XElement)
// LINQ to JSON : Queries in memory JSON DOM nodes (JsonNode, JObject)


// Out of memory / Expression - Tree providers (IQueryable<T>)
// capture the C# lambda expression/ sql like expressions as Expression Trees
// And translate them into remote query language before sending them over the wire
// LINQ to Entities (EF Core) : Translates C# into SQL for SQLite, SQL Server, PostgreSQl, etc.
// LINQ to MongoDB / CosmosDB : Translates C# into NoSql database queries

// CODE ----> EF CORE (ORM) ----> DB
// System.Data .Common or .Connector or .Adapter

// DTO - data transfer object

//Standard query adapters 


