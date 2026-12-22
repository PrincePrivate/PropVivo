Character hero1 = new Character();
hero1.Name = "Arjun";

Character hero2 = new Character();
hero2.Name = "Maya";

Console.WriteLine($"{hero1.Name} - HP:{hero1.Health}");
Console.WriteLine($"{hero2.Name} - HP:{hero2.Health}");

Character hero3 = new Character("Arjun");
Console.WriteLine(hero3.Name);

Character hero = new Character("Arjun");
hero.TakeDamage(20);
Console.WriteLine($"{hero.Name} - HP:{hero.Health}");

List<Character> squad = new()
{
    new Warrior("Thor"),
    new Mage("Merlin"),
    new Dragon("Smaug")
};

foreach (Character member in squad)
{
    member.Attack();
    if (member is IFLYABLE flyer)
    {
        flyer.Fly();
    }
}
