Character hero1 = new Character("Arjun");
// hero1.Name = "Arjun";

Character hero2 = new Character("Maya");
// hero2.Name = "Maya";




System.Console.WriteLine($"{hero1.Name} - HP: {hero1.Health}");
System.Console.WriteLine($"{hero2.Name} - HP: {hero2.Health}");

//hero1.Health = 999; // Cant change as it is set private

hero1.TakeDamage(20);

Console.WriteLine($"Remaining Health of {hero1.Name} - HP:  {hero1.Health}");


Warrior w = new("Thor");
Mage m = new("Gandalf");
w.HeavySlash();
m.CastFireBall();

w.Attack(40);

Dragon d = new Dragon("Red Dragon");
d.Attack();
d.Fly();

List<Character> squad = new()
{
    new Warrior("Thor"),
    new Mage("Gandalf"),
    new Dragon("Smaug")
};
foreach(Character c in squad)
{
    c.Attack();
    if (c is IflyAble flyer) flyer.Fly();
    c.TakeDamage(25);
    Console.WriteLine($"HP left : {c.Health}\n");
}
