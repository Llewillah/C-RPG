using Engine.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Engine.Factories;

namespace Engine.ViewModels
{
    public class GameSession
    {
        public World currentWorld { get; set; }
        public Player currentPlayer { get; set; }
        public Location currentLocation { get; set; }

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
    }
}
