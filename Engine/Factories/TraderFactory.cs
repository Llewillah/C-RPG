using System;
using System.Collections.Generic;
using System.Text;
using Engine.Models;

namespace Engine.Factories
{
    public static class TraderFactory
    {
        private static readonly List<Trader> _traders = new List<Trader>();

        static TraderFactory() 
        {
            Trader susan = new Trader("Susan");
            susan.AddItemToInventory(ItemFactory.CreateGameItem(001));

            Trader farmer = new Trader("Farmer");
            farmer.AddItemToInventory(ItemFactory.CreateGameItem(001));

            Trader herbalist = new Trader("Herbalist");
            herbalist.AddItemToInventory(ItemFactory.CreateGameItem(001));
            
            AddTraderToList(susan);
            AddTraderToList(farmer);
            AddTraderToList(herbalist);
        }

        public static Trader GetTraderByName(string name)
        {
            return _traders.FirstOrDefault(t => t.name == name);
        }

        private static void AddTraderToList(Trader trader)
        {
            if (!_traders.Any(t => t.name == trader.name))
            {
                _traders.Add(trader);
            }
            else 
            {
                throw new ArgumentException($"Trader with name {trader.name} already exists.");
            }
            
        }
    }
}
