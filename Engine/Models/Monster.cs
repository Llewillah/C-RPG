using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Engine.Models
{
    public class Monster : BaseNotification
    {
        private int _currentHitPoints;
        public int currentHitPoints
        {
            get { return _currentHitPoints; }
            set
            {
                _currentHitPoints = value;
                OnPropertyChanged(nameof(currentHitPoints));
            }
        }
        public string name { get; set; }
        public string imageName { get; set; }
        public int minDamage { get; set; }
        public int maxDamage { get; set; }
        public int maximumHitPoints { get; set; }
        public int rewardExperiencePoints { get; set; }
        public int rewardGold { get; set; }
        
        public ObservableCollection<ItemQuantity> inventory { get; set; }

        public Monster(string monsterName, string monsterImageName, int monsterMinDamage, int monsterMaxDamage, int monsterMaximumHitPoints, int monsterRewardExperiencePoints, int monsterRewardGold)
        {
            name = monsterName;
            imageName = $"/Engine;component/Images/Monsters/{monsterImageName}";
            minDamage = monsterMinDamage;
            maxDamage = monsterMaxDamage;
            maximumHitPoints = monsterMaximumHitPoints;
            currentHitPoints = maximumHitPoints;
            rewardExperiencePoints = monsterRewardExperiencePoints;
            rewardGold = monsterRewardGold;
            inventory = new ObservableCollection<ItemQuantity>();
        }
    }
}
