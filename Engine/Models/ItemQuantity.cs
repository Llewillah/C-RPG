using Engine.Factories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Models
{
    public class ItemQuantity
    {
        public int itemId { get;}
        public int quantity { get;}

        public string quantityItemDescription => $"{quantity} {ItemFactory.GetItemNameFromId(itemId)}";

        public ItemQuantity(int id, int qty)
        {
            itemId = id;
            quantity = qty;
        }
    }
}
