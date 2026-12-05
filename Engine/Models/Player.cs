using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;

namespace Engine.Models
{
    public class Player : BaseNotification
    {
        //propereties
        #region 
        private string _name;
        private string _charClass;
        private int _health;
        private int _experience;
        private int _level;
        private int _gold;

        public string name 
        { 
            get { return _name; } 
            set { _name = value; OnPropertyChanged(nameof(name)); } 
        }
        public string charClass 
        { 
            get { return _charClass; } 
            set { _charClass = value; OnPropertyChanged(nameof(charClass)); } 
        }
        public int health 
        { 
            get { return _health; } 
            set { _health = value; OnPropertyChanged(nameof(health)); } 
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
        public int gold 
        { 
            get { return _gold; } 
            set { _gold = value; OnPropertyChanged(nameof(gold)); } 
        }

        public ObservableCollection<GameItem> inventory { get; set; }

        public ObservableCollection<QuestStatus> quests { get; set; } = new ObservableCollection<QuestStatus>();

        public List<GameItem> weapons => inventory.Where(i => i is Weapon).ToList();

        #endregion

        public Player()
        {
            inventory = new ObservableCollection<GameItem>();
            quests = new ObservableCollection<QuestStatus>();
        }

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
