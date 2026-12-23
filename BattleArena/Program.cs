Character hero1 = new Character();
hero1 name = "Arjun";

Character hero2 = new Character();
hero2 name = "maya";

Console.WriteLine($"{hero1.name} - HP:{hero1.health}");
Console.WriteLine($"{hero2.name} - HP:{hero2.health}");



Character hero1 = new Character("Arjun");
Console.WriteLine(hero1.name);

Character hero = new Character("Arjun");
hero.TakeDamage(20);
Console.WriteLine(hero.health);










List<Character> squad = new()
{

    new Warrior("Thor"),
    new Mage("Merlin"),
    new Dragon ("Smaug")


};

