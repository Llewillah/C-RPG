using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Models
{
    public class QuestStatus : BaseNotification
    {
        private bool _isCompleted;
        public Quest quest { get;}
        public bool isCompleted
        {
            get { return _isCompleted; }
            set
            {
                _isCompleted = value;
                OnPropertyChanged();
            }
        }

        public QuestStatus(Quest quest)
        {
            this.quest = quest;
            isCompleted = false;
        }
    }
}
