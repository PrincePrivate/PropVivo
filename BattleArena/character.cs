using System.Numerics;

class Character
{
    public string Name;
    public int health = 100;
   
    public Character()

    {
     
    }
    public Character(string name)

    {
        Name = name;
    }

    public int Health { get; private set; }

    public void TakeDamage(int damage)
    {
        if (damage <= 0) return;
        Health -= damage;

    }


    public virtual void Attack() =>
        Console.WriteLine($"{Name} deals Attack! ");

    public void Attack(int power) =>
        Console.WriteLine($"{Name} deals {power} dmg!");


}

