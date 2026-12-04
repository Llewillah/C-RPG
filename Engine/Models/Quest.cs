using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Models
{
    public class Quest
    {
        public int id { get; set; }
        public string name { get; set; }
        public string description { get; set; }

        public List<ItemQuantity> requiredItems { get; set; }
        public List<ItemQuantity> rewardItems { get; set; }
        public int rewardExperiencePoints { get; set; }
        public int rewardGold { get; set; }

        public Quest(int questId, string questName, string questDescription, List<ItemQuantity> itemsRequired, List<ItemQuantity> itemsRewarded, int experienceReward, int goldReward)
        {
            id = questId;
            name = questName;
            description = questDescription;
            requiredItems = itemsRequired;
            rewardItems = itemsRewarded;
            rewardExperiencePoints = experienceReward;
            rewardGold = goldReward;
        }
    }
}
