namespace Engine.Models
{
    public class Monster : LivingEntity
    {
        public string imageName { get; set; }
        public int minDamage { get; set; }
        public int maxDamage { get; set; }
        public int rewardExperiencePoints { get; set; }
   

        public Monster(string monsterName, string monsterImageName, int monsterMinDamage, int monsterMaxDamage, int monsterMaximumHitPoints, int monsterRewardExperiencePoints, int monsterRewardGold)
        {
            name = monsterName;
            imageName = $"/Engine;component/Images/Monsters/{monsterImageName}";
            minDamage = monsterMinDamage;
            maxDamage = monsterMaxDamage;
            maximumHitPoints = monsterMaximumHitPoints;
            currentHitPoints = maximumHitPoints;
            rewardExperiencePoints = monsterRewardExperiencePoints;
            gold = monsterRewardGold;
        }
    }
}
