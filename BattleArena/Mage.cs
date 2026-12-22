using System;
using System.Collections.Generic;
using System.Text;

class Mage : Character
{
    public Mage(string name) : base(name) { }

    public void CastFireBall() =>
        Console.WriteLine($"{Name} casts Fire ball");
}