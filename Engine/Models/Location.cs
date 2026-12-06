using Engine.Factories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Engine.Models
{
    public class Location
    {
        public int xPos { get;}
        public int yPos { get;}
        public string name { get;}
        public string description { get;}
        public string imageName { get;}
        public List<Quest> quests { get; } = new List<Quest>();
        public List<MonsterEncounter> monsters { get;} = new List<MonsterEncounter>();

        public Trader traderHere { get; set; }

        public Location(int xPos, int yPos, string name, string description, string imageName)
        {
            this.xPos = xPos;
            this.yPos = yPos;
            this.name = name;
            this.description = description;
            this.imageName = imageName;
        }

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
