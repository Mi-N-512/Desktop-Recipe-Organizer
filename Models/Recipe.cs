using System;
using System.Collections.Generic;

namespace Recipe_Prog_Application.Models
{
    public class Recipe
    {
        // Variables: Name, Ingredients, Steps
        public string Name { get; set; }
        public List<Ingredient> Ingredients { get; set; }
        public List<string> Steps { get; set; }

        // Constructor initializes a Recipe object with a name and empty lists for Ingredients and Steps.
        public Recipe(string name)
        {
            Name = name;
            Ingredients = new List<Ingredient>();
            Steps = new List<string>();
        }

        // Adds an ingredient to the recipe's Ingredients list.
        public void AddIngredient(Ingredient ingredient)
        {
            Ingredients.Add(ingredient);
        }

        // Adds a step to the recipe's Steps list.
        public void AddStep(string step)
        {
            Steps.Add(step);
        }

        // Scales the quantities of all ingredients in the recipe by a given factor.
        public void Scale(double factor)
        {
            foreach (var ingredient in Ingredients)
            {
                ingredient.Quantity = (int)Math.Round(ingredient.Quantity * factor);
            }
        }

        // Computes and returns the total calories of all ingredients in the recipe.
        public int TotalCalories
        {
            get
            {
                int totalCalories = 0;
                foreach (var ingredient in Ingredients)
                {
                    totalCalories += ingredient.Calories;
                }
                return totalCalories;
            }
        }

        // Returns the name of the recipe when converted to string.
        public override string ToString()
        {
            return Name;
        }

        // Displays the recipe details, including ingredients and steps.
        public void DisplayRecipe()
        {
            // Implement this method as needed for your UI display
            // Example: Console.WriteLine or Debug.WriteLine for debugging
            System.Diagnostics.Debug.WriteLine($"Recipe: {Name}");
            System.Diagnostics.Debug.WriteLine("Ingredients:");
            foreach (var ingredient in Ingredients)
            {
                System.Diagnostics.Debug.WriteLine($"{ingredient.Name}: {ingredient.Quantity} {ingredient.Unit} - {ingredient.Calories} calories");
            }
            System.Diagnostics.Debug.WriteLine("Steps:");
            foreach (var step in Steps)
            {
                System.Diagnostics.Debug.WriteLine(step);
            }
        }

        // Creates and returns a deep clone of the recipe object.
        public Recipe Clone()
        {
            Recipe clone = new Recipe(this.Name);

            foreach (var ingredient in this.Ingredients)
            {
                clone.Ingredients.Add(new Ingredient(ingredient.Name, ingredient.Quantity, ingredient.Unit, ingredient.Calories, ingredient.FoodGroup));
            }

            foreach (var step in this.Steps)
            {
                clone.Steps.Add(step);
            }

            return clone;
        }

    } // End of class Recipe
} // End of namespace Recipe_Prog_Application.Models

/*
Bibliography
Doyle, B., 2016. C# PROGRAMMING: FROM PROBLEM ANALYSIS TO PROGRAM DESIGN. 5th ed. Boston: Cengage.
Farrell, J., 2017. Microsoft® Visual C#® 2017. 7th ed. Boston: Cengage.
Perkins, B., Hammer, J. V. & Reid, J. D., 2017. BEGINNING C# 7 Programming with Visual Studio 2017. Indianapolis: John Wiley & Sons, Inc.
Microsoft. 2024. Copilot-GPT (Version 4). [Large language model] [Image generator]. Available at: www.bing.com [Accessed: 26 june 2024]
*/