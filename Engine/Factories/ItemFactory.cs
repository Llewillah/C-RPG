using System;
using System.Collections.Generic;
using System.Text;
using Engine.Models;

namespace Engine.Factories
{
    public static class ItemFactory
    {
        private static List<GameItem> _basicItems;

        static ItemFactory()
        {
            _basicItems = new List<GameItem>();

            _basicItems.Add(new Weapon(1, "Rusty Sword", 5, 1, 5));
            _basicItems.Add(new Weapon(2, "Iron Dagger", 10, 2, 8));
        }

        public static GameItem CreateGameItem(int itemTypeId)
        {
            GameItem item = _basicItems.FirstOrDefault(item => item.itemId == itemTypeId);

            if (item != null) 
            { 
                return item.Clone();
            }

            return null;
        }
    }
}
