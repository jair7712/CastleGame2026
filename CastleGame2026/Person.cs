using static System.Console;

namespace CastleGame2026
{
    public class Person
    {
        public string Name;
        public string Role;
        public List<Item> Inventory = new List<Item>();


        // Constructor
        public Person(string name, string role)
        {
            Name = name;
            Role = role;
            setUpInventory();
        }
        public Person()
        {
            setUpInventory();
        }
        //no separation of concern between presentation and logic
        public void DisplayInventory()
        {
            WriteLine($"{Name}'s Inventory:");
            foreach (Item temporaryItem in Inventory)
            {
                WriteLine($"- {temporaryItem.ItemName}: {temporaryItem.ItemDescription} (Price: {temporaryItem.Price})");
            }

        }

        //separate presentation of a specific item from the logic of setting up the inventory
        public string GetInventoryInformation()
        {
            string output = $"{Name}'s Inventory:\n";
            //string output = Name + "'s Inventory:\n";

            foreach (Item temporaryItem in Inventory)
            {
                output += $"~ {temporaryItem.ItemName}: {temporaryItem.ItemDescription} (Price: {temporaryItem.Price})\n";
            }

            return output;
        }
        private void setUpInventory()
        {
            // Placeholder for inventory setup logic
            //arrayname.Length; 
            //arrayname.Length-1;
            //listname.Count;
            //listname.Count-1;

            //two steps
            Item map = new Item(
                "Map of E`ho)ne",
                "A detailed map showing various locations on the planet E`ho)ne.",
                0
                );
            Inventory.Add(map);

            //one step version 1
            //using a constructor with parameters
            Inventory.Add(
                new Item(
                    "Rock",
                    "Awesome rock description",
                    2.189
                    ));

            //one step version 2
            //using object initializer syntax
            Inventory.Add(
                new Item()
                {
                    ItemName = "Bottle of Water",
                    ItemDescription = "A refreshing bottle of water to quench your thirst.",
                    Price = 1
                }
                );


        }


    }
}