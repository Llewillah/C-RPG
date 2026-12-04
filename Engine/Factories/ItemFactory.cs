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

            _basicItems.Add(new Weapon(001, "Rusty Sword", 5, 1, 5));
            _basicItems.Add(new Weapon(002, "Iron Dagger", 10, 2, 8));

            _basicItems.Add(new GameItem(901, "Snake Fang", 1));
            _basicItems.Add(new GameItem(902, "Snake Skin", 2));
            _basicItems.Add(new GameItem(903, "Rat Tail", 1));
            _basicItems.Add(new GameItem(904, "Rat Fur", 2));
            _basicItems.Add(new GameItem(905, "Spider Fang", 1));
            _basicItems.Add(new GameItem(906, "Spider Silk", 2));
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
