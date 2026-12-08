using Engine.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Actions
{
    internal class Heal : IAction
    {
        private readonly GameItem _item;
        private readonly int _heal;

        public event EventHandler<string> OnActionPerformed;

        public Heal(GameItem item, int heal) 
        {
            if (item.type != GameItem.ItemType.Consumable) 
            {
                throw new ArgumentException($"{item.itemName} is not consumable");
            }

            _item = item;
            _heal = heal;
        }
        public void Execute(LivingEntity actor, LivingEntity target) 
        {
            string actorName = (actor is Player) ? "You" : $"The {actor.name}";
            string targetName = (actor is Player) ? "yourself" : $"the {target.name}";

            ReportResult($"{actorName} heal {targetName} for {_heal}");
            target.Heal(_heal);
        }

        private void ReportResult(string result) 
        {
            OnActionPerformed?.Invoke(this, result);
        }
    }
}
