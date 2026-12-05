using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Engine.Models
{
    public class Trader: BaseNotification
    {
        public string name { get; set; }

        public ObservableCollection<GameItem> inventory { get; set; } = new ObservableCollection<GameItem>();

        public Trader(string name) 
        {
            this.name = name;
        }

        public void AddItemToInventory(GameItem item)
        {
            inventory.Add(item);
        }

        public void RemoveItemFromInventory(GameItem item)
        {
            inventory.Remove(item);
        }
    }
}
