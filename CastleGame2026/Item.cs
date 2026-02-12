using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastleGame2026
{
    public class Item
    {
        public string ItemName = "Unknown Item";
        public string ItemDescription = "This item is unknowable.";
        public double Value = 3.24; //float (3.5f), double, decimal (3.5m)
        public int Price = 5;


        public Item(string itemName, string itemDescription, double value)
        {
            ItemName = itemName;
            ItemDescription = itemDescription;
            Value = value;
        }

        public Item()
        {
        }
    }
}