using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Models
{
    public class QuestStatus
    {
        public Quest quest { get; set; }
        public bool isCompleted { get; set; }

        public QuestStatus(Quest quest)
        {
            this.quest = quest;
            isCompleted = false;
        }
    }
}
