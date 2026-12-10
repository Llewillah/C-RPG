using Engine.Models;
using Engine.Shared;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Engine.Factories
{
    public static class MonsterFactory
    {
        private const string GAME_DATA_FILENAME = ".\\GameData\\Monsters.xml";
        private static readonly List<Monster> _baseMonsters = new List<Monster>();

        static MonsterFactory() 
        {
            if (File.Exists(GAME_DATA_FILENAME))
            {
                XmlDocument data = new XmlDocument();
                data.LoadXml(File.ReadAllText(GAME_DATA_FILENAME));

                string rootImagePath = data.SelectSingleNode("/Monsters").AttributeAsString("rootImagePath");

                LoadMonstersFromNodes(data.SelectNodes("/Monsters/Monster"), rootImagePath);
            }
            else
            {
                throw new FileNotFoundException($"Missing data file {GAME_DATA_FILENAME}");
            }
        }

        private static void LoadMonstersFromNodes(XmlNodeList nodes, string rootImagePath) 
        {
            if (nodes == null)
            {
                return;
            }

            foreach (XmlNode node in nodes) 
            {
                Monster monster = new Monster(node.AttributeAsInt("id"), node.AttributeAsString("name"), $".{rootImagePath}{node.AttributeAsString("imageName")}",
                    node.AttributeAsInt("maxHitPoints"), ItemFactory.CreateGameItem(node.AttributeAsInt("weaponId")),node.AttributeAsInt("rewardXp"), node.AttributeAsInt("gold"));

                XmlNodeList lootItemNodes = node.SelectNodes("./LootItems/LootItem");
                if (lootItemNodes != null) 
                {
                    foreach (XmlNode itemNode in lootItemNodes) 
                    {
                        monster.AddItemToLootTable(itemNode.AttributeAsInt("id"), itemNode.AttributeAsInt("percentage"));
                    }
                }

                _baseMonsters.Add(monster);
            }
        }
        
        public static Monster GetMonster(int id)
        {
            return _baseMonsters.FirstOrDefault(m => m.id == id)?.GetNewInstance();
        }
    }
}
