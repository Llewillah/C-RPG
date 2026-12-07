using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Models
{
    public class GameItem
    {

        public enum ItemType 
        { 
            Miscellaneous,
            Weapon
        }

        public ItemType type { get; }
        public int itemId { get;}
        public string itemName { get;}
        public int price { get;}
        public bool isUnique { get;}
        public int minDamage { get; }
        public int maxDamage { get; }

        public GameItem(ItemType type, int itemId, string itemName, int price, bool isUnique = false, int minDamage = 0, int maxDamage = 0)
        {
            this.type = type;
            this.itemId = itemId;
            this.itemName = itemName;
            this.price = price;
            this.isUnique = isUnique;
            this.minDamage = minDamage;
            this.maxDamage = maxDamage;
       }

        public GameItem Clone() 
        {
            return new GameItem(type, itemId, itemName, price, isUnique, minDamage, maxDamage);
        }
    }
}
