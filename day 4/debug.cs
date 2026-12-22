
using System;


class Character
{
   
    public virtual void Attack()
    {
        Console.WriteLine("Fight started");
    }

    // static variable belongs to the class
    public static bool isflyable = true;
}

class Warrior : Character
{
 
    public override void Attack()
    {
        Console.WriteLine("Attacking with Sword");
    }

   
    public virtual void hasEntered()
    {
        Console.WriteLine("The warrior is out of mage");
    }
}

class Mage : Warrior
{
    public override void hasEntered()
    {
        Console.WriteLine("Warrior has entered");

        Character.isflyable = false;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Character c1 = new Character();
        Warrior w1 = new Warrior();
        Mage m1 = new Mage();

        c1.Attack();
        w1.Attack();
        w1.hasEntered();
        m1.hasEntered();

        Console.WriteLine("Is flyable: " + Character.isflyable);
    }
}
