using Engine.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Engine.Factories;
using System.ComponentModel;

namespace Engine.ViewModels
{
    public class GameSession : BaseNotification
    {
        private Location _currentLocation;
        private Monster _currentMonster;
        public World currentWorld { get; set; }
        public Player currentPlayer { get; set; }
        public Location currentLocation
        {
            get { return _currentLocation; }
            set
            {
                _currentLocation = value;
                OnPropertyChanged(nameof(currentLocation));
                OnPropertyChanged(nameof(hasLocationToNorth));
                OnPropertyChanged(nameof(hasLocationToSouth));
                OnPropertyChanged(nameof(hasLocationToEast));
                OnPropertyChanged(nameof(hasLocationToWest));

                GivePlayerQuest();
                GetMonsterAtLocation();
            }
        }

        public Monster currentMonster 
        { 
            get { return _currentMonster; } 
            set 
            { 
                _currentMonster = value; 

                OnPropertyChanged(nameof(currentMonster));
                OnPropertyChanged(nameof(hasMonster));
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

        public bool hasMonster => currentMonster != null;
        
        public GameSession()
        {
            currentPlayer = new Player {
                name = "Player 1",
                charClass = "Warrior",
                health = 100,
                experience = 0,
                level = 1,
                gold = 100
            };

            currentWorld = WorldFactory.CreateWorld();
            currentLocation = currentWorld.LocationAt(0, -1);
        }

        public void MoveNorth()
        {
            if (hasLocationToNorth)
            {
                currentLocation = currentWorld.LocationAt(currentLocation.xPos, currentLocation.yPos + 1);
            }
        }

        public void MoveSouth()
        { 
            if (hasLocationToSouth)
            {
                currentLocation = currentWorld.LocationAt(currentLocation.xPos, currentLocation.yPos - 1);
            }
        }

        public void MoveEast()
        {
            if (hasLocationToEast)
            {
                currentLocation = currentWorld.LocationAt(currentLocation.xPos + 1, currentLocation.yPos);
            }
        }

        public void MoveWest()
        {
            if (hasLocationToWest)
            {
                currentLocation = currentWorld.LocationAt(currentLocation.xPos - 1, currentLocation.yPos);
            }
        }

        private void GivePlayerQuest()
        {
            foreach (Quest quest in currentLocation.quests)
            {
                if (!currentPlayer.quests.Any(q => q.quest.id == quest.id))
                {
                    currentPlayer.quests.Add(new QuestStatus(quest));
                }
            }
        }

        private void GetMonsterAtLocation() 
        {
            currentMonster = currentLocation.GetMonster();
        }
    }
}
