using Engine.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using Engine.Shared;

namespace Engine.Factories
{
    internal static class WorldFactory
    {
        private const string GAME_DATA_FILENAME = ".\\GameData\\Locations.xml";
        internal static World CreateWorld() 
        {
            World world = new World();

            if (File.Exists(GAME_DATA_FILENAME))
            {
                XmlDocument data = new XmlDocument();
                data.LoadXml(File.ReadAllText(GAME_DATA_FILENAME));

                string rootImagePath = data.SelectSingleNode("/Locations").AttributeAsString("rootImagePath");
                LoadLocationFromNodes(world, rootImagePath, data.SelectNodes("/Locations/Location"));

            }
            else
            {
                throw new FileNotFoundException($"Missing data file {GAME_DATA_FILENAME}");
            }

            return world;
        }

        private static void LoadLocationFromNodes(World world, string rootImagePath, XmlNodeList nodes) 
        {
            if (nodes == null) 
            {
                return;
            }

            foreach(XmlNode node in nodes)
            {
                Location location = new Location(node.AttributeAsInt("X"), node.AttributeAsInt("Y"), node.AttributeAsString("name"),
                    node.SelectSingleNode("./Description")?.InnerText ?? "", $".{rootImagePath}{node.AttributeAsString("imageName")}");

                AddMonsters(location, node.SelectNodes("./Monsters/Monster"));
                AddQuests(location, node.SelectNodes("./Quests/Quest"));
                AddTrader(location, node.SelectSingleNode("./Trader"));

                world.AddLocation(location);
            }
        }

        private static void AddMonsters(Location location, XmlNodeList monsters) 
        {
            if (monsters == null) 
            {
                return;
            }

            foreach (XmlNode node in monsters) 
            {
                location.AddMonster(node.AttributeAsInt("id"), node.AttributeAsInt("percent"));
            }
        }

        private static void AddQuests(Location location, XmlNodeList quests)
        {
            if (quests == null)
            {
                return;
            }

            foreach (XmlNode node in quests)
            {
                location.quests.Add(QuestFactory.GetQuest(node.AttributeAsInt("id")));
            }
        }

        private static void AddTrader(Location location, XmlNode trader)
        {
            if (trader == null)
            {
                return;
            }

            location.traderHere = TraderFactory.GetTraderById(trader.AttributeAsInt("id"));
        }
    }
}
