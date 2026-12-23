class Warrior : Character
{
    public Warrior(string name) : base(name) { }
    public void HeavySlash() =>
        Console.WriteLine($"{Name}")





       public override void Attack() =>
        Console.WriteLine($"{Name} swigs sword!");





}




