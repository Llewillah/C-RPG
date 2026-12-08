using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;


namespace Engine.Models
{
    public abstract class LivingEntity: BaseNotification
    {
        private string _name = "";
        private int _currentHitPoints;
        private int _maximumHitPoints;
        private int _gold;
        private int _level;
        private GameItem _currentWeapon;
        private GameItem _currentConsumable;

        public string name 
        {
            get { return _name; }
            private set 
            { 
                _name = value;
                OnPropertyChanged();
            }
        }

        public int currentHitPoints
        {
            get { return _currentHitPoints; }
            private set
            {
                _currentHitPoints = value;
                OnPropertyChanged();
            }
        }

        public int maximumHitPoints
        {
            get { return _maximumHitPoints; }
            protected set
            {
                _maximumHitPoints = value;
                OnPropertyChanged();
            }
        }

        public int gold
        {
            get { return _gold; }
            private set
            {
                _gold = value;
                OnPropertyChanged();
            }
        }

        public int level { 
            get { return _level; } 
            protected set 
            {
                _level = value;
                OnPropertyChanged();
            } 
        }
        public GameItem currentWeapon
        {
            get { return _currentWeapon; }
            set 
            {
                if (currentWeapon != null) 
                {
                    _currentWeapon.action.OnActionPerformed -= RaiseActionPerformedEvent;
                }

                _currentWeapon = value;

                if (currentWeapon != null)
                {
                    _currentWeapon.action.OnActionPerformed += RaiseActionPerformedEvent;
                }

                OnPropertyChanged();
            }
        }

        public GameItem currentConsumable 
        {
            get { return _currentConsumable; }
            set 
            {
                if (_currentConsumable != null) 
                {
                    _currentConsumable.action.OnActionPerformed -= RaiseActionPerformedEvent;
                }

                _currentConsumable = value;

                if (_currentConsumable != null)
                {
                    _currentConsumable.action.OnActionPerformed += RaiseActionPerformedEvent;
                }

                OnPropertyChanged();
            }
        }
        public ObservableCollection<GameItem> inventory { get;} = new ObservableCollection<GameItem>();

        public ObservableCollection<GroupedInventoryItem> groupedInventory { get;} = new ObservableCollection<GroupedInventoryItem>();

        public List<GameItem> weapons => inventory.Where(i => i.type == GameItem.ItemType.Weapon).ToList();

        public List<GameItem> consumables => inventory.Where(i => i.type == GameItem.ItemType.Consumable).ToList();
        public bool hasConsumable => consumables.Any();

        public bool isDead => currentHitPoints <= 0;

        public event EventHandler<string> OnActionPerformed;
        public event EventHandler OnKilled;

        protected LivingEntity(string name, int maximumHitPoints, int gold, int level = 1)
        {
            this.name = name;
            this.maximumHitPoints = maximumHitPoints;
            currentHitPoints = maximumHitPoints;
            this.gold = gold;
            this.level = level;
        }
        public void UseCurrentWeapon(LivingEntity target) 
        {
            currentWeapon.PerformAction(this, target);
        }

        public void UseCurrentConsumable() 
        {
            currentConsumable.PerformAction(this, this);
            RemoveItemFromInventory(currentConsumable);
        }
        public void TakeDamage(int damage) 
        {
            currentHitPoints -= damage;

            if (isDead) 
            {
                currentHitPoints = 0;
                RaiseOnKilledEvent();
            }
        }

        public void Heal(int heal) 
        {
            currentHitPoints += heal;

            if (currentHitPoints >= maximumHitPoints) 
            {
                FullHeal();
            }
        }

        public void FullHeal() 
        {
            currentHitPoints = maximumHitPoints;
        }

        public void AddGold(int gold) 
        {
            this.gold += gold; 
        }

        public void SpendGold(int gold) 
        {
            if (gold > this.gold) 
            {
                throw new ArgumentOutOfRangeException($"{name} only has {this.gold} gold");
            }

            this.gold -= gold;
        }

        public void AddItemToInventory(GameItem item)
        {
            inventory.Add(item);

            if (item.isUnique)
            {
                groupedInventory.Add(new GroupedInventoryItem(item, 1));
            }
            else 
            {
                if (!groupedInventory.Any(g => g.item.itemId == item.itemId)) 
                { 
                    groupedInventory.Add(new GroupedInventoryItem(item, 0));
                }

                groupedInventory.First(g => g.item.itemId == item.itemId).quantity++;
            }
            
            OnPropertyChanged(nameof(weapons));
            OnPropertyChanged(nameof(consumables));
            OnPropertyChanged(nameof(hasConsumable));
        }

        public void RemoveItemFromInventory(GameItem item)
        {
            inventory.Remove(item);

            GroupedInventoryItem groupedInventoryItemToRemove = item.isUnique ? groupedInventory.FirstOrDefault(g => g.item == item) :
                groupedInventory.FirstOrDefault(g => g.item.itemId == item.itemId);
            
            if (groupedInventoryItemToRemove != null)
            {
                if (groupedInventoryItemToRemove.quantity == 1)
                {
                    groupedInventory.Remove(groupedInventoryItemToRemove);
                }
                else 
                {
                    groupedInventoryItemToRemove.quantity--;
                }
            }

            OnPropertyChanged(nameof(weapons));
            OnPropertyChanged(nameof(consumables));
            OnPropertyChanged(nameof(hasConsumable));
        }

        public void RemoveItemsFromInventory(List<ItemQuantity> itemQuantities) 
        {
            foreach (ItemQuantity itemQuantity in itemQuantities) 
            {
                for (int i = 0; i < itemQuantity.quantity; i++) 
                {
                    RemoveItemFromInventory(inventory.First(item => item.itemId == itemQuantity.itemId));
                }
            }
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

        private void RaiseActionPerformedEvent(object sender, string result) 
        {
            OnActionPerformed?.Invoke(this, result);
        }
        private void RaiseOnKilledEvent() 
        {
            OnKilled?.Invoke(this, new System.EventArgs());
        }
    }
}
