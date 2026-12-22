class Character
{
    public string Name { get; set; } = string.Empty;
    public int Health { get; private set; } = 100;

    public Character()
    {
    }

    public Character(string name)
    {
        Name = name;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0) return;
        Health = Math.Max(0, Health - damage);
    }

    public virtual void Attack() =>
        Console.WriteLine($"{Name} deals Attack!");

    public void Attack(int power) =>
        Console.WriteLine($"{Name} deals {power} dmg!");
}
