using System;
using System.Collections.Generic;
using System.Text;
using Engine.Actions;
using Engine.Models;
using System.IO;
using System.Xml;
using System.Linq.Expressions;

namespace Engine.Factories
{
    public static class ItemFactory
    {
        private const string GAME_DATA_FILENAME = ".\\GameData\\GameItems.xml";
        private static readonly List<GameItem> _basicItems = _basicItems = new List<GameItem>();


        // 000 - 100 Player weapons, 101 - 150 Consumable, 151 - 200 Ingredients, 801 - 900 Monster weapons, 901 - Quest items / loot drops
        static ItemFactory()
        {
            if (File.Exists(GAME_DATA_FILENAME))
            {
                XmlDocument data = new XmlDocument();
                data.LoadXml(File.ReadAllText(GAME_DATA_FILENAME));

                LoadItemsFromNodes(data.SelectNodes("/GameItems/Weapons/Weapon"));
                LoadItemsFromNodes(data.SelectNodes("/GameItems/HealingItems/HealingItem"));
                LoadItemsFromNodes(data.SelectNodes("/GameItems/MiscellaneousItems/MiscellaneousItem"));

            } else 
            {
                throw new FileNotFoundException($"Missing data file {GAME_DATA_FILENAME}");
            }
        }

        private static void LoadItemsFromNodes(XmlNodeList nodes) 
        {
            if (nodes == null) 
            {
                return;
            }

            foreach(XmlNode node in nodes)
            {
                GameItem.ItemType itemType = DetermineItemType(node.Name);

                GameItem newItem = new GameItem(itemType, GetXmlAttributeAsInt(node, "id"),  GetXmlAttributeAsString(node, "name"), GetXmlAttributeAsInt(node, "price"),
                    itemType == GameItem.ItemType.Weapon);

                if (itemType == GameItem.ItemType.Weapon)
                {
                    newItem.action = new AttackWithWeapon(newItem, GetXmlAttributeAsInt(node, "minDamage"), GetXmlAttributeAsInt(node, "maxDamage"));
                } else if (itemType == GameItem.ItemType.Consumable) 
                {
                    newItem.action = new Heal(newItem, GetXmlAttributeAsInt(node, "heal"));
                }

                _basicItems.Add(newItem);
            }
        }

        private static GameItem.ItemType DetermineItemType(string type) 
        {
            switch (type) 
            {
                case "Weapon":
                    return GameItem.ItemType.Weapon;
                case "HealingItem":
                    return GameItem.ItemType.Consumable;
                default:
                    return GameItem.ItemType.Miscellaneous;
            }
        }

        public static GameItem CreateGameItem(int itemTypeId)
        {
            return _basicItems.FirstOrDefault(item => item.itemId == itemTypeId)?.Clone();
        }

        public static string GetItemNameFromId(int id)
        {
            return _basicItems.FirstOrDefault(i => i.itemId == id)?.itemName ?? "";
        }

        private static int GetXmlAttributeAsInt(XmlNode node, string attributeName)
        {
            return Convert.ToInt32(GetXmlAttribute(node, attributeName));
        }

        private static string GetXmlAttributeAsString(XmlNode node, string attributeName)
        {
            return GetXmlAttribute(node, attributeName);
        }

        private static string GetXmlAttribute(XmlNode node, string attributeName)
        {
            XmlAttribute attribute = node.Attributes?[attributeName];

            if (attribute == null)
            {
                throw new ArgumentException($"The attribute '{attributeName}' does not exist");
            }

            return attribute.Value;
        }
    }
}
