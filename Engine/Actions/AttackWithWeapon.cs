using Engine.Models;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Engine.Actions
{
    public class AttackWithWeapon : BaseAction, IAction
    {
        private readonly int _minDamage;
        private readonly int _maxDamage;

        public AttackWithWeapon(GameItem item, int minDamage, int maxDamage) : base(item)
        {
            if (item.type != GameItem.ItemType.Weapon) 
            {
                throw new ArgumentException($"{item.itemName} is not a weapon");
            }

            if (minDamage < 0) 
            {
                throw new ArgumentException($"minDamage should not be below 0");
            }

            if (maxDamage < minDamage)
            {
                throw new ArgumentException($"maxDamage should not be below minDamage");
            }

            _minDamage = minDamage;
            _maxDamage = maxDamage;
        }

        public void Execute(LivingEntity actor, LivingEntity target) 
        {
            int damage = RandomNumberGenerator.NumberBetween(_minDamage, _maxDamage);

            string actorName = (actor is Player) ? "You" : $"The {actor.name}";
            string targetName = (target is Player) ? "you" : $"the {target.name}";

            if (damage == 0)
            {
                ReportResult($"{actorName} missed {targetName}!");
            }
            else
            {
                ReportResult($"{actorName} hit {targetName} for {damage} damage.");
                target.TakeDamage(damage);
            }
        }
    }
}
