using System;
using System.Collections.Generic;
using System.Text;
using Engine.Models;

namespace Engine.Factories
{
    public static class RecipeFactory
    {
        private static readonly List<Recipe> _recipes = new List<Recipe>();

        static RecipeFactory() 
        {
            Recipe granolaBar = new Recipe(1, "Granola Bar");
            granolaBar.AddIngredient(151, 1);
            granolaBar.AddIngredient(152, 1);
            granolaBar.AddIngredient(153, 1);
            granolaBar.AddOutput(101, 1);

            _recipes.Add(granolaBar);
        }

        public static Recipe RecipeById(int id) 
        {
            return _recipes.FirstOrDefault(x => x.id == id);
        }
    }
}
