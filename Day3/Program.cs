// int attendance = 78;

// if(attendance >= 75){
//     Console.WriteLine("Eligible for exam");
// }
// else{
//     Console.WriteLine("Not Eligible");
// }

// Ternary operator
// string status = (attendance >= 75) ? "Passed" : "Detained";
// Console.WriteLine("You're " + status);

// String Interpolation
// var name = "Anshul"
// var name = 234;
// var name = "234";
// Console.WriteLine($"Hello {name}");

// For Loop
// for(int i = 1; i <= 3; i++)
// {
//     Console.WriteLine($"Attempt {i}");
// }

// while loop
// var battery = 10;
// while(battery > 0)
// {
//     Console.WriteLine($"Your battery percentage is {battery}");
//     battery--;
// }

// foreach
// string[] squads = {"Quantum Compilers", "Stark Stack", "Binary Marvels", "Vibranium Core"};
// foreach(var squad in squads)
// {
//     Console.WriteLine(squad);
// }

// Console.Write("Enter your name: ");
// string? name = Console.ReadLine();

// Console.Write("Enter your birth year: ");
// int.TryParse(Console.ReadLine(), out int birthYear);

// Console.WriteLine($"Hi {name}, you are roughly {2026 - birthYear} years old");

// using Microsoft.VisualBasic;

// var attempt = 3;

// start:
// Console.Write("Enter your name: ");
// string? name = Console.ReadLine();
// if(string.IsNullOrEmpty(name))
// {
//     attempt--;
//     if(attempt == 0)
//     {
//         goto attemptCompleted;
//     }
//     else
//     {
//         Console.WriteLine($"You have {attempt} attempts left");
//     }
//     goto start;

// }
// Console.Write("Enter your birth year(yyyy) :");
// int.TryParse(Console.ReadLine(), out int birthYear);

// Console.WriteLine($"Hey {name}, you're roughly {DateAndTime.Now.Year - birthYear} years old");
// goto end;

// attemptCompleted:
// Console.WriteLine($"Your all attempts are completed");

// end:
// Console.WriteLine("Thankyou");


// var unit_no = 3;
// while(unit_no > 0)
//  {
//      Console.WriteLine($"Your Unit_no is {unit_no}");
//     Attempt--;
// } void unit_no()
//  {
//     start:
    
//     Console.WriteLine("Enter owner's Unit number");
//     int.TryParse(Console.ReadLine(), out int unit_no);
//     while (unit_no <= 0)
//     {
//         Console.WriteLine("Invalid input");
//         goto start;
//     }
//     return unit_no;
        
//      }
    
