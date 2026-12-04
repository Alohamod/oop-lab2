using System;

namespace lab2
{
    public class Program
    {
        static void Main(string[] args)
        {
            var archer = new Archer("Artos", 0, 0, 100f, 15f);
            var fort = new Fort("tyaplyap", 10, 10, 30f);
            var house = new MobileHouse("zvezdasmerti", 5, 5);

            Console.WriteLine($"крч {archer.id}, {fort.id}, {house.id}");
            Console.WriteLine(archer.hp);

            IAttacker attacker = fort;
            attacker.attack(archer);
            Console.WriteLine(archer.hp);

            IMoveable mover = house;
            mover.Move(3, -2);
            Console.WriteLine($"крч, {house.poz_x}, {house.poz_y}" );
        }
    }
}