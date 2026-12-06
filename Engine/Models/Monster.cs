namespace Engine.Models
{
    public class Monster : LivingEntity
    {
        public string imageName { get; }
        public int minDamage { get; }
        public int maxDamage { get;}
        public int rewardExperiencePoints { get;}
   

        public Monster(string monsterName, string monsterImageName, int monsterMinDamage, int monsterMaxDamage, int monsterMaximumHitPoints, int monsterRewardExperiencePoints, int monsterRewardGold)
            : base (monsterName, monsterMaximumHitPoints, monsterRewardGold)
        {
            imageName = $"/Engine;component/Images/Monsters/{monsterImageName}";
            minDamage = monsterMinDamage;
            maxDamage = monsterMaxDamage;
            rewardExperiencePoints = monsterRewardExperiencePoints;
        }
    }
}
