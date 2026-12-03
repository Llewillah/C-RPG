using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Engine.Models
{
    public class Player : INotifyPropertyChanged
    {
        private string _name;
        private string _charClass;
        private int _health;
        private int _experience;
        private int _level;
        private int _gold;

        public string name 
        { 
            get { return _name; } 
            set { _name = value; OnPropertyChanged("name"); } 
        }
        public string charClass 
        { 
            get { return _charClass; } 
            set { _charClass = value; OnPropertyChanged("charClass"); } 
        }
        public int health 
        { 
            get { return _health; } 
            set { _health = value; OnPropertyChanged("health"); } 
        }
        public int experience 
        { 
            get { return _experience; } 
            set { _experience = value; OnPropertyChanged("experience"); } 
        }
        public int level 
        { 
            get { return _level; } 
            set { _level = value; OnPropertyChanged("level"); } 
        }
        public int gold 
        { 
            get { return _gold; } 
            set { _gold = value; OnPropertyChanged("gold"); } 
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
