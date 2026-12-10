using Engine.Models;
using Engine.Shared;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Engine.Factories
{
    public static class RecipeFactory
    {
        private const string GAME_DATA_FILENAME = ".\\GameData\\Recipes.xml";
        private static readonly List<Recipe> _recipes = new List<Recipe>();

        static RecipeFactory() 
        {
            if (File.Exists(GAME_DATA_FILENAME))
            {
                XmlDocument data = new XmlDocument();
                data.LoadXml(File.ReadAllText(GAME_DATA_FILENAME));

                LoadRecipesFromNodes(data.SelectNodes("/Recipes/Recipe"));
            }
            else
            {
                throw new FileNotFoundException($"Missing data file {GAME_DATA_FILENAME}");
            }
        }

        private static void LoadRecipesFromNodes(XmlNodeList nodes) 
        {
            if (nodes == null)
            {
                return;
            }

            foreach (XmlNode node in nodes) 
            {
                Recipe recipe = new Recipe(node.AttributeAsInt("id"), node.SelectSingleNode("./Name")?.InnerText ?? "");

                foreach (XmlNode itemNode in node.SelectNodes("./Ingredients/Item")) 
                {
                    recipe.AddIngredient(itemNode.AttributeAsInt("id"), itemNode.AttributeAsInt("quantity"));
                }

                foreach (XmlNode itemNode in node.SelectNodes("./OutputItems/Item"))
                {
                    recipe.AddOutput(itemNode.AttributeAsInt("id"), itemNode.AttributeAsInt("quantity"));
                }

                _recipes.Add(recipe);
            }
        }

        public static Recipe RecipeById(int id) 
        {
            return _recipes.FirstOrDefault(x => x.id == id);
        }
    }
}
