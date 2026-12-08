using System;
using System.Collections.Generic;
using System.Text;
using Engine.Actions;
using Engine.Models;

namespace Engine.Factories
{
    public static class ItemFactory
    {
        private static readonly List<GameItem> _basicItems = _basicItems = new List<GameItem>();


        // 000 - 100 Player weapons, 101 - 150 Consumable, 151 - 200 Ingredients, 801 - 900 Monster weapons, 901 - Quest items / loot drops
        static ItemFactory()
        {
            //weapons
            BuildWeaponItem(001, "Rusty Sword", 5, 1, 3);
            BuildWeaponItem(002, "Iron Dagger", 10, 2, 5);

            BuildWeaponItem(801, "Snake Fangs", 0, 0, 2);
            BuildWeaponItem(802, "Rat Claws", 0, 0, 2);
            BuildWeaponItem(803, "Spider Fangs", 0, 0, 4);

            // Consumable
            BuildHealingItem(101, "Leftovers", 5, 2);

            //Ingredients
            BuildMiscellaneousItem(151, "Oats", 1);
            BuildMiscellaneousItem(152, "Honey", 2);
            BuildMiscellaneousItem(153, "Raisin", 2);

            //monster drops
            BuildMiscellaneousItem(901, "Snake Fang", 1);
            BuildMiscellaneousItem(902, "Snake Skin", 2);
            BuildMiscellaneousItem(903, "Rat Tail", 1);
            BuildMiscellaneousItem(904, "Rat Fur", 2);
            BuildMiscellaneousItem(905, "Spider Fang", 1);
            BuildMiscellaneousItem(906, "Spider Silk", 2);
        }

        public static GameItem CreateGameItem(int itemTypeId)
        {
            return _basicItems.FirstOrDefault(item => item.itemId == itemTypeId)?.Clone();
        }

        private static void BuildMiscellaneousItem(int id, string name, int price)  
        {
            _basicItems.Add(new GameItem(GameItem.ItemType.Miscellaneous, id, name, price));
        }

        private static void BuildWeaponItem(int id, string name, int price, int minDamage, int maxDamage)
        {
            GameItem weapon = new GameItem(GameItem.ItemType.Weapon, id, name, price, true);

            weapon.action = new AttackWithWeapon(weapon, minDamage, maxDamage);

            _basicItems.Add(weapon);
        }

        private static void BuildHealingItem(int id, string name, int price, int heal) 
        {
            GameItem item = new GameItem(GameItem.ItemType.Consumable, id, name, price);
            item.action = new Heal(item, heal);
            _basicItems.Add(item);
            
        }

        public static string GetItemNameFromId(int id)
        {
            return _basicItems.FirstOrDefault(i => i.itemId == id)?.itemName ?? "";
        }
    }
}
