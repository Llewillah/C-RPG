using Engine.Factories;

namespace Engine.Models
{
    public class Monster : LivingEntity
    {
        private readonly List<ItemPercentage> _lootTable = new List<ItemPercentage>();
        public int id { get; }
        public string imageName { get; }
        public int rewardExperiencePoints { get;}
   

        public Monster(int id, string monsterName, string monsterImageName, int monsterMaximumHitPoints, GameItem currentWeapon, int monsterRewardExperiencePoints, int monsterRewardGold)
            : base (monsterName, monsterMaximumHitPoints, monsterRewardGold)
        {
            this.id = id;
            imageName = monsterImageName;
            this.currentWeapon = currentWeapon;
            rewardExperiencePoints = monsterRewardExperiencePoints;
        }

        public void AddItemToLootTable(int id, int percentage) 
        {
            _lootTable.RemoveAll(ip => ip.id == id);

            _lootTable.Add(new ItemPercentage(id, percentage));
        }

        public Monster GetNewInstance() 
        {
            Monster newMonster = new Monster(id, name, imageName, maximumHitPoints, currentWeapon, rewardExperiencePoints, gold);

            foreach (ItemPercentage itemPercentage in _lootTable) 
            {
                newMonster.AddItemToLootTable(itemPercentage.id, itemPercentage.percentage);

                if (RandomNumberGenerator.NumberBetween(1, 100) <= itemPercentage.percentage) 
                {
                    newMonster.AddItemToInventory(ItemFactory.CreateGameItem(itemPercentage.id));
                }
            }

            return newMonster;
        }
    }
}
