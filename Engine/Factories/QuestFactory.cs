using System;
using System.Collections.Generic;
using System.Text;
using Engine.Models;

namespace Engine.Factories
{
    static class QuestFactory
    {
        private static readonly List<Quest> _quests = new List<Quest>();

        static QuestFactory() 
        { 
            List<ItemQuantity> itemsRequired = new List<ItemQuantity>();
            List<ItemQuantity> itemsRewarded = new List<ItemQuantity>();

            itemsRequired.Add(new ItemQuantity(901, 5)); //5 snake fang
            itemsRewarded.Add(new ItemQuantity(002, 1)); //1 Iron Dagger

            _quests.Add(new Quest(1, "Clear the herb garden", "Defeat snakes in the herb garden.", itemsRequired, itemsRewarded, 25, 10));
        }

        internal static Quest GetQuest(int id) 
        { 
            return _quests.FirstOrDefault(q => q.id == id);
        }
    }
}
