using Engine.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Factories
{
    public static class MonsterFactory
    {
        public static Monster GetMonster(int id)
        {
            switch (id)
            {
                case 1:
                    Monster snake = new Monster("Snake", "Snake.png", 4, 5, 1);

                    snake.currentWeapon = ItemFactory.CreateGameItem(801);
                    AddItem(snake, 901, 25);
                    AddItem(snake, 902, 75);
                    return snake;
                case 2:
                    Monster rat = new Monster("Rat", "Rat.png", 5, 5, 1);
                    rat.currentWeapon = ItemFactory.CreateGameItem(802);
                    AddItem(rat, 903, 25);
                    AddItem(rat, 904, 75);

                    return rat;
                case 3:
                    Monster spider = new Monster("Giant Spider", "GiantSpider.png", 10, 10, 3);
                    spider.currentWeapon = ItemFactory.CreateGameItem(803);
                    AddItem(spider, 905, 25);
                    AddItem(spider, 906, 75);

                    return spider;
                default:
                    throw new ArgumentException(string.Format($"MonsterType '{id}' does not exist"));
            }
        }

        private static void AddItem(Monster mon, int id, int percentage) 
        {
            if (RandomNumberGenerator.NumberBetween(1, 100) <= percentage) 
            { 
                mon.AddItemToInventory(ItemFactory.CreateGameItem(id));
            }
        }
    }
}
