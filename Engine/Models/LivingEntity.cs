using System.Collections.ObjectModel;


namespace Engine.Models
{
    public abstract class LivingEntity: BaseNotification
    {
        private string _name = "";
        private int _currentHitPoints;
        private int _maximumHitPoints;
        private int _gold;

        public string name 
        {
            get { return _name; }
            set 
            { 
                _name = value;
                OnPropertyChanged(nameof(name));
            }
        }

        public int currentHitPoints
        {
            get { return _currentHitPoints; }
            set
            {
                _currentHitPoints = value;
                OnPropertyChanged(nameof(currentHitPoints));
            }
        }

        public int maximumHitPoints
        {
            get { return _maximumHitPoints; }
            set
            {
                _maximumHitPoints = value;
                OnPropertyChanged(nameof(maximumHitPoints));
            }
        }

        public int gold
        {
            get { return _gold; }
            set
            {
                _gold = value;
                OnPropertyChanged(nameof(gold));
            }
        }

        public ObservableCollection<GameItem> inventory { get; set; } = new ObservableCollection<GameItem>();

        public List<GameItem> weapons => inventory.Where(i => i is Weapon).ToList();

        public void AddItemToInventory(GameItem item)
        {
            inventory.Add(item);
            OnPropertyChanged(nameof(weapons));
        }

        public void RemoveItemFromInventory(GameItem item)
        {
            inventory.Remove(item);
            OnPropertyChanged(nameof(weapons));
        }
    }
}
