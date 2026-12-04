using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Models
{
    public class GameItem
    {
        public int itemId { get; set; }
        public string itemName { get; set; }
        public int price { get; set; }

        public GameItem(int id, string name, int itemPrice)
        {
            itemId = id;
            itemName = name;
            price = itemPrice;
        }

        public GameItem Clone() 
        {
            return new GameItem(itemId, itemName, price);
        }
    }
}
