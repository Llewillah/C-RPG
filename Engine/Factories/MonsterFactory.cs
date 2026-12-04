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

                    AddItem(snake, 9001, 25);
                    AddItem(snake, 9002, 75);
                    return snake;
                case 2:
                    Monster rat = new Monster("Rat", "Rat.png", 5, 5, 1);

                    AddItem(rat, 9003, 25);
                    AddItem(rat, 9004, 75);

                    return rat;
                case 3:
                    Monster spider = new Monster("Giant Spider", "GiantSpider.png", 10, 10, 3);

                    AddItem(spider, 9005, 25);
                    AddItem(spider, 9006, 75);

                    return spider;
                default:
                    throw new ArgumentException(string.Format("MonsterType '{0}' does not exist", id));
            }
        }

        private static void AddItem(Monster mon, int id, int percentage) 
        {
            if (RandomNumberGenerator.NumberBetween(1, 100) <= percentage) 
            { 
                mon.inventory.Add(new ItemQuantity(id, 1));
            }
        }
    }
}
