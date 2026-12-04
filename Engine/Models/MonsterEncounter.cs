using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Models
{
    public class MonsterEncounter
    {
        public int monsterId { get; set; }
        public int encounterPercentage { get; set; }

        public MonsterEncounter(int monsterId, int encounterPercentage)
        {
            this.monsterId = monsterId;
            this.encounterPercentage = encounterPercentage;
        }
    }
}
