using Engine.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.ViewModels
{
    public class GameSession
    {
        public Player currentPlayer { get; set; }

        public GameSession()
        {
            currentPlayer = new Player();
            currentPlayer.name = "Player 1";
            currentPlayer.charClass = "Warrior";
            currentPlayer.health = 100;
            currentPlayer.experience = 0;
            currentPlayer.level = 1;
            currentPlayer.gold = 100;
        }
    }
}
