using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace CastleGame2026
{
    class GameEngine
    {
        //multiple 
        public List<Castle> Castles { get; set; } = new List<Castle>();
        public Person Player;
        Castle CurrentCastle;

        public void SetUpWorld()
        {

            CurrentCastle = Castles[0];
            CurrentCastle.CastleName = "Grand Castle";
            CurrentCastle.Description = "A super fun place to explore.";
            Title = CurrentCastle.CastleName;

            Player = new Person("Alex", "Adventurer");
            CurrentCastle.NPCMerchant = new Person("Zara", "Merchant");

            //TODO: add worlds to list and select current world
            Run();
        }
        public void Run()
        {
            WriteLine(Title);
            WriteLine($"Welcome to {CurrentCastle.CastleName}!");
            WriteLine($"{CurrentCastle.Description}");
            WriteLine($"You have been named {Player.Name}.");
            WriteLine($"Would you like to change your name?");
            WriteLine($"Enter y for yes. Any other key will begin the game.");
            string input = ReadLine();

            if (input.ToLower() == "y")
            {
                WriteLine("Enter your new name:");
                string newName = ReadLine();
                if (!string.IsNullOrWhiteSpace(newName))
                {
                    Player.Name = newName;
                }
                WriteLine($"Your name has been changed to {Player.Name}.");
            }
            WriteLine("note: Displaying using DisplayInventory method:");
            Player.DisplayInventory();

            WriteLine("note: Displaying inventory using GetInventoryInformation method:");
            WriteLine(Player.GetInventoryInformation());

            WriteLine($".....game starts here....");
            ReadKey(); //temporary for window to stay open
        }
    }
}
