using System.Collections.ObjectModel;


namespace Engine.Models
{
    public class Player : LivingEntity
    {
        //propereties
        #region 
        private string _charClass;
        private int _experience;
        private int _level;

        public string charClass 
        { 
            get { return _charClass; } 
            set { _charClass = value; OnPropertyChanged(nameof(charClass)); } 
        }
        public int experience 
        { 
            get { return _experience; } 
            set { _experience = value; OnPropertyChanged(nameof(experience)); } 
        }
        public int level 
        { 
            get { return _level; } 
            set { _level = value; OnPropertyChanged(nameof(level)); } 
        }

        public ObservableCollection<QuestStatus> quests { get; set; } = new ObservableCollection<QuestStatus>();

        #endregion

        public Player()
        {
        }

        public bool HasAllItems(List<ItemQuantity> items) 
        {
            foreach (ItemQuantity item in items)
            {
                if (inventory.Count(i => i.itemId == item.itemId) < item.quantity)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
