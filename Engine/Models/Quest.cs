using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Models
{
    public class Quest
    {
        public int id { get;}
        public string name { get; }
        public string description { get; }
        public List<ItemQuantity> requiredItems { get;}
        public List<ItemQuantity> rewardItems { get; }
        public int rewardExperiencePoints { get; }
        public int rewardGold { get; }

        public string toolTipContents => description + Environment.NewLine + Environment.NewLine +
            "Items to complete quest" + Environment.NewLine +
            "=======================" + Environment.NewLine +
            string.Join(Environment.NewLine, requiredItems.Select(i => i.quantityItemDescription)) +
            Environment.NewLine + Environment.NewLine +
            "Rewards" + Environment.NewLine +
            "=======================" + Environment.NewLine +
            $"{rewardExperiencePoints} experience points" + Environment.NewLine +
            $"{rewardGold} gold" + Environment.NewLine +
            string.Join(Environment.NewLine, rewardItems.Select(i => i.quantityItemDescription));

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
