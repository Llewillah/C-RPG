using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Models
{
    public class Weapon: GameItem
    {
        public int minDamage { get; set; }
        public int maxDamage { get; set; }
        public Weapon(int id, string name, int itemPrice, int minDmg, int maxDmg) : base(id, name, itemPrice, true)
        {
            minDamage = minDmg;
            maxDamage = maxDmg;
        }

        public new Weapon Clone()
        {
            return new Weapon(itemId, itemName, price, minDamage, maxDamage);
        }
    }
}
