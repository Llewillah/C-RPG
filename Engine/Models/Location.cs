using Engine.Factories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Models
{
    public class Location
    {
        public int xPos { get; set; }
        public int yPos { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string imageName { get; set; }
        public List<Quest> quests { get; set; } = new List<Quest>();
        public List<MonsterEncounter> monsters { get; set; } = new List<MonsterEncounter>();

        public Trader traderHere { get; set; }

        public void AddMonster(int monsterId, int encounterPercentage)
        {
            if (monsters.Exists(m => m.monsterId == monsterId))
            {
                monsters.Find(m => m.monsterId == monsterId).encounterPercentage = encounterPercentage;
            }
            else
            {
                monsters.Add(new MonsterEncounter(monsterId, encounterPercentage));
            }
        }

        public Monster GetMonster() 
        {
            if (!monsters.Any()){
                return null;
            }

            int chance = monsters.Sum(m => m.encounterPercentage);

            int randInt = RandomNumberGenerator.NumberBetween(1, chance);

            int total = 0;

            foreach(MonsterEncounter monster in monsters)
            {
                total += monster.encounterPercentage;
                if (randInt <= total)
                {
                    return MonsterFactory.GetMonster(monster.monsterId);
                }
            }

            return MonsterFactory.GetMonster(monsters.Last().monsterId);
        }
    }
}
