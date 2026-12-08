using Engine.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Actions
{
    internal class Heal : BaseAction, IAction
    {
        private readonly int _heal;

        public Heal(GameItem item, int heal) : base(item)
        {
            if (item.type != GameItem.ItemType.Consumable) 
            {
                throw new ArgumentException($"{item.itemName} is not consumable");
            }

            _heal = heal;
        }
        public void Execute(LivingEntity actor, LivingEntity target) 
        {
            string actorName = (actor is Player) ? "You" : $"The {actor.name}";
            string targetName = (actor is Player) ? "yourself" : $"the {target.name}";

            ReportResult($"{actorName} heal {targetName} for {_heal}");
            target.Heal(_heal);
        }
    }
}
