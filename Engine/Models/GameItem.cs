using Engine.Actions;

namespace Engine.Models
{
    public class GameItem
    {

        public enum ItemType 
        { 
            Miscellaneous,
            Weapon,
            Consumable
        }

        public ItemType type { get; }
        public int itemId { get;}
        public string itemName { get;}
        public int price { get;}
        public bool isUnique { get;}
        public IAction action { get; set; }

        public GameItem(ItemType type, int itemId, string itemName, int price, bool isUnique = false, IAction action = null)
        {
            this.type = type;
            this.itemId = itemId;
            this.itemName = itemName;
            this.price = price;
            this.isUnique = isUnique;
            this.action = action;
        }

        public void PerformAction(LivingEntity actor, LivingEntity target) 
        {
            action?.Execute(actor, target);
        }

        public GameItem Clone() 
        {
            return new GameItem(type, itemId, itemName, price, isUnique, action);
        }
    }
}
