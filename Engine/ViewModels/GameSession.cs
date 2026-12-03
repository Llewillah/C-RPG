using Engine.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Engine.Factories;
using System.ComponentModel;

namespace Engine.ViewModels
{
    public class GameSession : INotifyPropertyChanged
    {
        private Location _currentLocation;
        public World currentWorld { get; set; }
        public Player currentPlayer { get; set; }
        public Location currentLocation
        {
            get { return _currentLocation; }
            set
            {
                _currentLocation = value;
                OnPropertyChanged("currentLocation");
                OnPropertyChanged("hasLocationToNorth");
                OnPropertyChanged("hasLocationToSouth");
                OnPropertyChanged("hasLocationToEast");
                OnPropertyChanged("hasLocationToWest");
            }
        }

        public bool hasLocationToNorth
        {
            get { return currentWorld.LocationAt(currentLocation.xPos, currentLocation.yPos + 1) != null; }
        }

        public bool hasLocationToSouth
        {
            get { return currentWorld.LocationAt(currentLocation.xPos, currentLocation.yPos - 1) != null; }
        }

        public bool hasLocationToEast
        {
            get { return currentWorld.LocationAt(currentLocation.xPos + 1, currentLocation.yPos) != null; }
        }

        public bool hasLocationToWest
        {
            get { return currentWorld.LocationAt(currentLocation.xPos - 1, currentLocation.yPos) != null; }
        }

        public GameSession()
        {
            currentPlayer = new Player();
            currentPlayer.name = "Player 1";
            currentPlayer.charClass = "Warrior";
            currentPlayer.health = 100;
            currentPlayer.experience = 0;
            currentPlayer.level = 1;
            currentPlayer.gold = 100;

            WorldFactory factory = new WorldFactory();
            currentWorld = factory.CreateWorld();
            currentLocation = currentWorld.LocationAt(0, -1);
        }

        public void MoveNorth()
        {
            Location newLocation = currentWorld.LocationAt(currentLocation.xPos, currentLocation.yPos + 1);
            if (newLocation != null)
            {
                currentLocation = newLocation;
            }
        }

        public void MoveSouth()
        {
            Location newLocation = currentWorld.LocationAt(currentLocation.xPos, currentLocation.yPos - 1);
            if (newLocation != null)
            {
                currentLocation = newLocation;
            }
        }

        public void MoveEast()
        {
            Location newLocation = currentWorld.LocationAt(currentLocation.xPos + 1, currentLocation.yPos);
            if (newLocation != null)
            {
                currentLocation = newLocation;
            }
        }

        public void MoveWest()
        {
            Location newLocation = currentWorld.LocationAt(currentLocation.xPos - 1, currentLocation.yPos);
            if (newLocation != null)
            {
                currentLocation = newLocation;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
