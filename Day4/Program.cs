using System.IO.Compression;

namespace Dotnet
{
    class Program{
         public static void Main(string[] args)
    {
        Character p1 = new Mage();
        Character p2 = new Warrior();

        p1.Attack();
        // p1.Fly();

        p2.Attack();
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


