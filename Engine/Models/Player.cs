using System.Collections.ObjectModel;


namespace Engine.Models
{
    public class Player : LivingEntity
    {
        //propereties
        #region 
        private string _charClass;
        private int _experience;

        public string charClass 
        { 
            get { return _charClass; } 
            set { _charClass = value; OnPropertyChanged(); } 
        }
        public int experience 
        { 
            get { return _experience; } 
            private set { 
                _experience = value; 
                OnPropertyChanged();
                SetLevel();
            } 
        }

        public ObservableCollection<QuestStatus> quests { get;} = new ObservableCollection<QuestStatus>();

        #endregion

        public event EventHandler OnLeveledUp;

        public Player(string name, string charClass, int experience, int maximumHitPoints, int gold) : base(name, maximumHitPoints, gold) 
        {
            this.charClass = charClass;
            this.experience = experience;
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

        public void AddExperience(int experience) 
        {
            this.experience += experience;
        }

        private void SetLevel() 
        {
            int originalLevel = level;

            level = experience / 100 + 1;

            if (level != originalLevel) 
            {
                maximumHitPoints = level * 10;

                OnLeveledUp?.Invoke(this, System.EventArgs.Empty);
            }
        }
    }
}
