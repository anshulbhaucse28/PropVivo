using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

class Dragon : Character, IflyAble
{
    public Dragon(string name) : base(name) { }

    public override void Attack()
    {
        Console.WriteLine($"{Name} breathes fire!!");
    }
    public void Fly() =>
       Console.WriteLine($"{Name} takes flight!");
}