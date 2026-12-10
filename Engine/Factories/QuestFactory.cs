using Engine.Models;
using Engine.Shared;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Engine.Factories
{
    static class QuestFactory
    {
        private const string GAME_DATA_FILENAME = ".\\GameData\\Quests.xml";
        private static readonly List<Quest> _quests = new List<Quest>();

        static QuestFactory() 
        {
            if (File.Exists(GAME_DATA_FILENAME))
            {
                XmlDocument data = new XmlDocument();
                data.LoadXml(File.ReadAllText(GAME_DATA_FILENAME));

                LoadQuestsFromNodes(data.SelectNodes("/Quests/Quest"));
            }
            else
            {
                throw new FileNotFoundException($"Missing data file {GAME_DATA_FILENAME}");
            }
        }

        private static void LoadQuestsFromNodes(XmlNodeList nodes) 
        {
            if (nodes == null)
            {
                return;
            }

            foreach (XmlNode node in nodes) 
            {
                List<ItemQuantity> itemsToComplete = new List<ItemQuantity>();
                List<ItemQuantity> itemRewards = new List<ItemQuantity>();

                foreach (XmlNode itemNode in node.SelectNodes("./ItemsToComplete/Item")) 
                {
                    itemsToComplete.Add(new ItemQuantity(itemNode.AttributeAsInt("id"), itemNode.AttributeAsInt("quantity")));
                }

                foreach (XmlNode itemNode in node.SelectNodes("./RewardItems/Item"))
                {
                    itemRewards.Add(new ItemQuantity(itemNode.AttributeAsInt("id"), itemNode.AttributeAsInt("quantity")));
                }

                _quests.Add(new Quest(node.AttributeAsInt("id"), node.SelectSingleNode("./Name")?.InnerText ?? "", node.SelectSingleNode("./Description")?.InnerText ?? "",
                    itemsToComplete, itemRewards, node.AttributeAsInt("rewardExperience"), node.AttributeAsInt("rewardGold")));

            }
        }

        internal static Quest GetQuest(int id) 
        { 
            return _quests.FirstOrDefault(q => q.id == id);
        }
    }
}
