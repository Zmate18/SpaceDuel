using System;
using System.Text;
using SpaceDuel.AbstractFactory;
using SpaceDuel.Game;
using SpaceDuel.Singleton;

namespace SpaceDuel
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("+--------------------------------+");
            Console.WriteLine("|            ŰRPÁRBAJ            |");
            Console.WriteLine("+--------------------------------+");
            Console.WriteLine();

            string name = ConsoleInput.ReadText("Add meg az űrhajód nevét", "Nova");

            ShipyardFactory[] shipyards =
            {
                new FighterShipyard(),
                new CruiserShipyard()
            };

            Console.WriteLine();
            Console.WriteLine("Válassz hajótípust:");
            for (int i = 0; i < shipyards.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {shipyards[i].Description}");
            }

            int choice = ConsoleInput.ReadNumber("Választás", 1, shipyards.Length);
            ShipyardFactory playerShipyard = shipyards[choice - 1];

            ShipyardFactory enemyShipyard = shipyards[new Random().Next(shipyards.Length)];

            Console.WriteLine();

            Starship player = new FleetCommand(playerShipyard).Deploy(name);
            Starship enemy = new FleetCommand(enemyShipyard).Deploy("Kalóz");

            Dogfight dogfight = new Dogfight(player, enemy);
            dogfight.Start();

            Console.WriteLine();
            Console.WriteLine("+------- KAPITÁNYI NAPLÓ -------+");
            CaptainsLog.GetInstance().Print();
            Console.WriteLine($"Összesen {CaptainsLog.GetInstance().EntryCount} bejegyzés.");

            Console.WriteLine();
            Console.WriteLine("Nyomj meg egy gombot a kilépéshez...");

            Console.ReadKey();
        }
    }
}
