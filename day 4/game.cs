
using System; // Fixed: correct namespace

class Game {
    public interface Isflyable
    {
        void fly();
    }

    class Character {
        public virtual void Attack() {
            Console.WriteLine("fight started ");
        }

        public static bool Isflyable = true;
    }

    class Warrior : Character, Isflyable
    {
        public override void Attack()
        {
            Console.WriteLine("with Sword");
        }

        public virtual void HasEntered()
        {
            Console.WriteLine("the warrior is out of mage");
        }

        public virtual void fly()
        {
            Console.WriteLine("the warrior Has ented the mage");
        }
    }

    class Mage : Warrior
    {
        public override void HasEntered()
        {
            Console.WriteLine("warrior has entered");
            Character.Isflyable = false; 
        }
    }

    public static void Main()
    {
        Character c1 = new Character();
        Warrior w1 = new Warrior(); 
        Mage m1 = new Mage();       

        c1.Attack();
        w1.Attack();
        w1.HasEntered(); 
        m1.HasEntered(); 
    }
}
