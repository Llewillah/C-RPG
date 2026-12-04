using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Models
{
    public class ItemQuantity
    {
        public int itemId { get; set; }
        public int quantity { get; set; }

        public ItemQuantity(int id, int qty)
        {
            itemId = id;
            quantity = qty;
        }
    }
}
