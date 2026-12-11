using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Models
{
    public class Recipe
    {
        public int id { get; }
        public string name { get; }
        public List<ItemQuantity> ingredients { get; } = new List<ItemQuantity>(0);
        public List<ItemQuantity> output { get; } = new List<ItemQuantity>(0);

        public string toolTipContents =>
            "Ingredients" + Environment.NewLine +
            "===========" + Environment.NewLine +
            string.Join(Environment.NewLine, ingredients.Select(i => i.quantityItemDescription)) +
            Environment.NewLine + Environment.NewLine +
            "Creates" + Environment.NewLine +
            "===========" + Environment.NewLine +
            string.Join(Environment.NewLine, output.Select(i => i.quantityItemDescription));

        public Recipe(int id, string name) 
        {
            this.id = id;
            this.name = name;
        }

        public void AddIngredient(int itemId, int quantity) 
        {
            if (!ingredients.Any(x => x.itemId == itemId)) 
            {
                ingredients.Add(new ItemQuantity(itemId, quantity));
            }
        }

        public void AddOutput(int itemId, int quantity)
        {
            if (!output.Any(x => x.itemId == itemId))
            {
                output.Add(new ItemQuantity(itemId, quantity));
            }
        }
    }
}
