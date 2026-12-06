using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Models
{
    public class GroupedInventoryItem : BaseNotification
    {
        private GameItem _item;
        private int _quantity;

        public GameItem item
        {
            get { return _item; }
            set 
            { 
                _item = value; 
                OnPropertyChanged(nameof(item));
            }
        }

        public int quantity
        {
            get { return _quantity; }
            set
            {
                _quantity = value;
                OnPropertyChanged(nameof(quantity));
            }
        }

        public GroupedInventoryItem(GameItem item, int quantity)
        {
            this.item = item;
            this.quantity = quantity;
        }
    }
}
