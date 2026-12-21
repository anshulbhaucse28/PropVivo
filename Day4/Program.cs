using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO.Compression;
using System.Net.Cache;
using System.Runtime.CompilerServices;
using System.Security.AccessControl;

namespace Day4
{
    class Program{
         public static void Main(string[] args)
    {
        Character mage = new Mage();
        Character hero = new Warrior();

        mage.Attack();

        ((Mage)mage).Fly();

        hero.Attack();
        }
    }
}


interface IFlyAble
{
    public void Fly();
}

class Character
{
    public int health;
    public string? name;

    public string? ablity;

    public Character(){}

    virtual public void Attack()
    {
        System.Console.WriteLine("Basic Attack");
    }

}

class Mage :  Character, IFlyAble
{
    int health = 70;
    string name = "Gandalf-TheGrey";
    string ability = "heal";
    public override void Attack()
    {
        System.Console.WriteLine("Mage attack with fire");
    }

    public void Fly()
    {
        System.Console.WriteLine("Mage flies with magic spells");
    }
}

class Warrior : Character
{   

    int health = 100;
    string name = "Agyl";
    string ability = "Smash";
    public override void Attack()
    {
        System.Console.WriteLine("Warrior attacks with a mace");
    }
}


// Method - reusable block of code
// Key parts - access modifiers, return type, menthod name, parameter list, signature, body, return statement
// optional modifiers - static, const, virtual
// static method - binds the mehod to class itself rather than a specific object instance
// async method - allows asynchronous exceution, use await with the io opeation 

// parameters - Value parameters 
//              Reference parameters (ref int a)
// optional parameters - defines default value in signature, s
// should always be at last(unless using parms), value must be compile time constant(literals, enum, null,default, const)
// skip midddle optional parameters by naming the ones you pass- e.g. (excited : true)


// Collections - structured objects or containers that group related items so we can perform operations on a signle unit
// System.Collections.Generic
// T[] <array_name> = new T[<size_of_array>];
// cannot grow or shrink once created

// int[] marks = new int[4];
// int[] marks = {60, 70, 80, 90};
// int[] marks = new int[60, 70, 80, 90];

// marks[0] = 60;
// marks[1] = 70;
// marks[2] = 80;
// marks[3] = 90;

// int [] marks = new int[9];

// System.Console.WriteLine($"First student marks : {marks[0]}");
// System.Console.WriteLine($"Total students : {marks.Length}");

// string[] days = {"Mon", "Tues", "Wed", "Thu", "Fri"};
// for(int i = 0; i < days.Length; i++)
// {
//     System.Console.WriteLine(days[i]);
// } 

// Built-in Array helper methods

// int[] prices = {450, 120, 890, 300};
// // prices.Sort();
// Array.Sort(prices);
// Array.Reverse(prices);
// foreach(int price in prices)
// {
//     System.Console.Write($"{price}, ");
// }
// System.Console.WriteLine("The highest price is " + prices[0]);



// List<T> - Dynamic array
// can grow and shrink
// no IndexOutOfRange error


// var ciites = new List<string> {"Jaipur", "Delhi", "Mumbai"};
// System.Console.WriteLine($"Total cities : {ciites.Count}");

// ciites.Add("Surat");
// ciites.Add("Indore");
// ciites.Remove("Delhi");

// foreach(string city in ciites)
// {
//     System.Console.WriteLine($"- {city}");
// }

// Dictionary
// No duplication of key is allowed
// contains unique record by key

// var studentScores = new Dictionary<string, int>
// {
//     {"Aarav", 88},
//     {"Atharv", 94},
//     // {"Aarav", 100}, // error
// };

// foreach(var entry in studentScores)
// {
//     System.Console.WriteLine($"{entry.Key} : {entry.Value}");
// }

// HashSet<T>
// membership tests and deduplication
// unordered and unique items
// No positional indexing

// Queue<T> / Stack<T>
// FIFO pipelines / LIFO undo or call stacks
// strict arrival and removal order
// Only inserts and pops from a ends


// Concurrent* / Immutable
// multithreaded or snapshot safe work
// varies by structure
// Higher allocation/copying costs on writes

// Debugging

// int tempCount = 10;
// tempCount++;

// System.Console.WriteLine("Hello world");

// F9 - breakpoint
// F10 - Step Over
// F11 - Step in
// F5 - Run the project