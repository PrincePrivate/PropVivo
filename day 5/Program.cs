Character hero1 = new Character();
hero1.name = "Kishan";

Character hero2 = new Character();
hero2.name = "Omkar";

Console.WriteLine($"{hero1.name}- HP: {hero1.Health}");
Console.WriteLine($"{hero2.name}- HP: {hero2.Health}");


Character hero1 = new Character("Arjun");
Console.WriteLine(hero1.name);
Character hero2 = new Character("Omkar");
Console.WriteLine(hero2.name);


List<Character> squad = new(){
	new Warrior("Thor"),
	new Mage("Merlin"),
	new Dragon("Smaug")
};

foreach (Character c in squad)
{
	c.Attack();
	if (c is IFlyable flyer) flyer.Fly();
	c.TakeDamage(25);
	Console.WriteLine($"HP left: {c.Health}\n");
}
