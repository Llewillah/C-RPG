using Engine.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Engine.Factories;
using Engine.EventArgs;
using System.ComponentModel;

namespace Engine.ViewModels
{
    public class GameSession : BaseNotification
    {
        public event EventHandler<GameMessageEventArgs> onMessageRaised;
        private Location _currentLocation;
        private Monster _currentMonster;
        private Trader _currentTrader;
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

                CompleteQuestAtLocation();
                GivePlayerQuest();
                GetMonsterAtLocation();
                currentTrader = currentLocation.traderHere;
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

                if (currentMonster != null)
                {
                    RaiseMessage("");
                    RaiseMessage($"You see a {currentMonster.name} here!");
                }
            }
        }

        public Weapon currentWeapon { get; set; }

        public Trader currentTrader 
        {
            get { return _currentTrader; }
            set 
            { 
                _currentTrader = value; 

                OnPropertyChanged(nameof(currentTrader));
                OnPropertyChanged(nameof(hasTrader));
            }
        }
        public bool hasLocationToNorth => currentWorld.LocationAt(currentLocation.xPos, currentLocation.yPos + 1) != null;

        public bool hasLocationToSouth => currentWorld.LocationAt(currentLocation.xPos, currentLocation.yPos - 1) != null;

        public bool hasLocationToEast => currentWorld.LocationAt(currentLocation.xPos + 1, currentLocation.yPos) != null;

        public bool hasLocationToWest => currentWorld.LocationAt(currentLocation.xPos - 1, currentLocation.yPos) != null;

        public bool hasMonster => currentMonster != null;

        public bool hasTrader => currentTrader != null;

        public GameSession()
        {
            currentPlayer = new Player
            {
                name = "Player 1",
                charClass = "Warrior",
                health = 10,
                experience = 0,
                level = 1,
                gold = 100
            };

            currentWorld = WorldFactory.CreateWorld();
            currentLocation = currentWorld.LocationAt(0, -1);

            if (!currentPlayer.weapons.Any())
            {
                currentPlayer.AddItemToInventory(ItemFactory.CreateGameItem(001));
            }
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

        private void CompleteQuestAtLocation()
        {
            foreach (Quest quest in currentLocation.quests)
            {
                QuestStatus questToComplete = currentPlayer.quests.SingleOrDefault(q => q.quest.id == quest.id && !q.isCompleted);
                
                if (questToComplete != null)
                {
                    if (currentPlayer.HasAllItems(quest.requiredItems))
                    {
                        foreach (ItemQuantity itemQuantity in quest.requiredItems)
                        {
                            for (int i = 0; i < itemQuantity.quantity; i++)
                            {
                                currentPlayer.RemoveItemFromInventory(currentPlayer.inventory.First(item => item.itemId == itemQuantity.itemId));
                            }
                        }

                        RaiseMessage("");
                        RaiseMessage($"You have completed the '{quest.name}' quest!");
                        RaiseMessage($"You receive {quest.rewardExperiencePoints} experience points");
                        RaiseMessage($"You receive {quest.rewardGold} gold");
                        currentPlayer.experience += quest.rewardExperiencePoints;
                        currentPlayer.gold += quest.rewardGold;
                        foreach (ItemQuantity itemQuantity in quest.rewardItems)
                        {
                            GameItem rewardItem = ItemFactory.CreateGameItem(itemQuantity.itemId);
                            currentPlayer.AddItemToInventory(rewardItem);
                            RaiseMessage($"You receive a {rewardItem.itemName}");
                        }
                        questToComplete.isCompleted = true;
                    }
                }
            }
        }

        private void GivePlayerQuest()
        {
            foreach (Quest quest in currentLocation.quests)
            {
                if (!currentPlayer.quests.Any(q => q.quest.id == quest.id))
                {
                    currentPlayer.quests.Add(new QuestStatus(quest));

                    RaiseMessage("");
                    RaiseMessage($"You have accepted the quest: {quest.name}");
                    RaiseMessage(quest.description);

                    RaiseMessage("To complete it, return with:");
                    foreach (ItemQuantity itemQuantity in quest.requiredItems)
                    {
                        RaiseMessage($"   {itemQuantity.quantity} {ItemFactory.CreateGameItem(itemQuantity.itemId).itemName}");
                    }

                    RaiseMessage("You will receive the following rewards upon completion:");
                    RaiseMessage($"   {quest.rewardExperiencePoints} experience points");
                    RaiseMessage($"   {quest.rewardGold} gold");

                    foreach (ItemQuantity itemQuantity1 in quest.rewardItems)
                    {
                        RaiseMessage($"   {itemQuantity1.quantity} {ItemFactory.CreateGameItem(itemQuantity1.itemId).itemName}");
                    }
                }
            }
        }

        private void GetMonsterAtLocation()
        {
            currentMonster = currentLocation.GetMonster();
        }

        private void RaiseMessage(string message)
        {
            onMessageRaised?.Invoke(this, new GameMessageEventArgs(message));
        }

        public void AttackMonster()
        {
            if (currentWeapon == null)
            {
                RaiseMessage("You have no weapon to attack with!");
                return;
            }

            if (currentMonster == null)
            {
                RaiseMessage("There is no monster here to attack!");
                return;
            }

            int damageToMonster = RandomNumberGenerator.NumberBetween(currentWeapon.minDamage, currentWeapon.maxDamage);

            if (damageToMonster == 0)
            {
                RaiseMessage($"You missed the {currentMonster.name}!");
            }
            else
            {
                currentMonster.currentHitPoints -= damageToMonster;
                RaiseMessage($"You hit the {currentMonster.name} for {damageToMonster} points.");
            }

            if (currentMonster.currentHitPoints <= 0)
            {
                RaiseMessage("");
                RaiseMessage($"You have defeated the {currentMonster.name}!");

                currentPlayer.experience += currentMonster.rewardExperiencePoints;
                currentPlayer.gold += currentMonster.rewardGold;

                foreach (ItemQuantity itemQuantity in currentMonster.inventory)
                {
                    GameItem item = ItemFactory.CreateGameItem(itemQuantity.itemId);
                    currentPlayer.AddItemToInventory(item);
                    RaiseMessage($"You loot {itemQuantity.quantity} {item.itemName}(s).");
                }

                GetMonsterAtLocation();
            }
            else
            {
                int damageToPlayer = RandomNumberGenerator.NumberBetween(currentMonster.minDamage, currentMonster.maxDamage);

                if (damageToPlayer == 0)
                {
                    RaiseMessage($"The {currentMonster.name} missed you!");
                }
                else
                {
                    currentPlayer.health -= damageToPlayer;
                    RaiseMessage($"The {currentMonster.name} hit you for {damageToPlayer} points.");

                }

                if (currentPlayer.health <= 0)
                {
                    RaiseMessage("");
                    RaiseMessage($"You have been defeated by the {currentMonster.name}! You are taken back home to recover.");

                    currentLocation = currentWorld.LocationAt(0, -1);
                    currentPlayer.health = currentPlayer.level * 10;
                }
            }
        }
    }
}
