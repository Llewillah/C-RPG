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
        private Player _currentPlayer;
        private Location _currentLocation;
        private Monster _currentMonster;
        private Trader _currentTrader;
        public World currentWorld { get; }
        public Player currentPlayer
        {
            get
            { return _currentPlayer; }
            set
            {
                if (_currentPlayer != null)
                {
                    _currentPlayer.OnKilled -= OnCurrentPlayerKilled;
                    _currentPlayer.OnLeveledUp -= OnCurrentPlayerLeveledUp;
                    _currentPlayer.OnActionPerformed -= OnCurrentPlayerActionPerformed;
                }

                _currentPlayer = value;

                if (_currentPlayer != null)
                {
                    _currentPlayer.OnKilled += OnCurrentPlayerKilled;
                    _currentPlayer.OnLeveledUp += OnCurrentPlayerLeveledUp;
                    _currentPlayer.OnActionPerformed += OnCurrentPlayerActionPerformed;
                }
            }
        }
        public Location currentLocation
        {
            get { return _currentLocation; }
            set
            {
                _currentLocation = value;

                OnPropertyChanged();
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
                if (_currentMonster != null)
                {
                    _currentMonster.OnKilled -= OnCurrentMonsterKilled;
                    _currentMonster.OnActionPerformed -= OnCurrentMonsterActionPerformed;
                }

                _currentMonster = value;

                if (currentMonster != null)
                {
                    _currentMonster.OnKilled += OnCurrentMonsterKilled;
                    _currentMonster.OnActionPerformed += OnCurrentMonsterActionPerformed;

                    RaiseMessage("");
                    RaiseMessage($"You see a {currentMonster.name} here!");
                }

                OnPropertyChanged();
                OnPropertyChanged(nameof(hasMonster));
            }
        }

        public Trader currentTrader
        {
            get { return _currentTrader; }
            set
            {
                _currentTrader = value;

                OnPropertyChanged();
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
            currentPlayer = new Player("Player 1", "Warror", 0, 10, 0)
            {
            };



            if (!currentPlayer.weapons.Any())
            {
                currentPlayer.AddItemToInventory(ItemFactory.CreateGameItem(001));
            }

            currentPlayer.AddItemToInventory(ItemFactory.CreateGameItem(101));
            currentPlayer.AddItemToInventory(ItemFactory.CreateGameItem(151));
            currentPlayer.AddItemToInventory(ItemFactory.CreateGameItem(152));
            currentPlayer.AddItemToInventory(ItemFactory.CreateGameItem(153));

            currentPlayer.LearnRecipe(RecipeFactory.RecipeById(1));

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

        private void CompleteQuestAtLocation()
        {
            foreach (Quest quest in currentLocation.quests)
            {
                QuestStatus questToComplete = currentPlayer.quests.SingleOrDefault(q => q.quest.id == quest.id && !q.isCompleted);

                if (questToComplete != null)
                {
                    if (currentPlayer.HasAllItems(quest.requiredItems))
                    {
                        currentPlayer.RemoveItemsFromInventory(quest.requiredItems);

                        RaiseMessage("");
                        RaiseMessage($"You have completed the '{quest.name}' quest!");
                        RaiseMessage($"You receive {quest.rewardExperiencePoints} experience points");
                        RaiseMessage($"You receive {quest.rewardGold} gold");
                        currentPlayer.AddExperience(quest.rewardExperiencePoints);
                        currentPlayer.AddGold(quest.rewardGold);
                        foreach (ItemQuantity itemQuantity in quest.rewardItems)
                        {
                            GameItem rewardItem = ItemFactory.CreateGameItem(itemQuantity.itemId);
                            RaiseMessage($"You receive a {rewardItem.itemName}");
                            currentPlayer.AddItemToInventory(rewardItem);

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

        public void AttackMonster()
        {
            if (currentPlayer.currentWeapon == null)
            {
                RaiseMessage("You have no weapon to attack with!");
                return;
            }

            if (currentMonster == null)
            {
                RaiseMessage("There is no monster here to attack!");
                return;
            }

            currentPlayer.UseCurrentWeapon(currentMonster);

            if (currentMonster.isDead)
            {
                GetMonsterAtLocation();
            }
            else
            {
                currentMonster.UseCurrentWeapon(currentPlayer);
            }
        }

        public void UseCurrentConsumable()
        {
            if (currentPlayer.currentConsumable == null) 
            {
                RaiseMessage("You have no consumable to use!");
                return;
            }
            currentPlayer.UseCurrentConsumable();
        }

        public void CraftItem(Recipe recipe) 
        {
            if (currentPlayer.HasAllItems(recipe.ingredients))
            {
                currentPlayer.RemoveItemsFromInventory(recipe.ingredients);

                foreach (ItemQuantity itemQuantity in recipe.output) 
                {
                    for (int i = 0; i < itemQuantity.quantity; i++) 
                    {
                        GameItem outputItem = ItemFactory.CreateGameItem(itemQuantity.itemId);
                        currentPlayer.AddItemToInventory(outputItem);
                        RaiseMessage($"You crafted 1 {outputItem.itemName}"); 
                    }
                }
            }
            else 
            {
                RaiseMessage("You do not have the required ingredients");

                foreach (ItemQuantity itemQuantity in recipe.ingredients) 
                {
                    RaiseMessage($"{itemQuantity.quantity} {ItemFactory.GetItemNameFromId(itemQuantity.itemId)}");
                }
            }
        }

        private void OnCurrentPlayerKilled(object sender, System.EventArgs eventArgs)
        {
            RaiseMessage("");
            RaiseMessage("You have been defeated!");

            currentLocation = currentWorld.LocationAt(0, -1);
            currentPlayer.FullHeal();
        }

        private void OnCurrentMonsterKilled(object sender, System.EventArgs eventArgs)
        {
            RaiseMessage("");
            RaiseMessage($"You have defeated the {currentMonster.name}!");

            RaiseMessage($"You receive {currentMonster.rewardExperiencePoints} experience");
            currentPlayer.AddExperience(currentMonster.rewardExperiencePoints);

            RaiseMessage($"You receive {currentMonster.gold} gold");
            currentPlayer.AddGold(currentMonster.gold);

            foreach (GameItem item in currentMonster.inventory)
            {
                RaiseMessage($"You recieve one {item.itemName}");
                currentPlayer.AddItemToInventory(item);
            }
        }

        private void OnCurrentPlayerLeveledUp(object sender, System.EventArgs eventArgs)
        {
            RaiseMessage($"You are now level {currentPlayer.level}!");
        }

        private void OnCurrentPlayerActionPerformed(object sender, string result)
        {
            RaiseMessage(result);
        }

        public void OnCurrentMonsterActionPerformed(object sender, string result)
        {
            RaiseMessage(result);
        }

        private void RaiseMessage(string message)
        {
            onMessageRaised?.Invoke(this, new GameMessageEventArgs(message));
        }
    }
}
