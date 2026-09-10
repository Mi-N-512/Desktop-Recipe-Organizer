using Recipe_Prog_Application.Models;
using System;
using System.Collections.Generic;
using Windows.UI.Popups;
using Windows.UI.Xaml.Controls;

namespace Recipe_Prog_Application.Util
{
    public class Menu
    {
        // Variables: IngredientNameTextBox, IngredientQuantityTextBox, IngredientUnitComboBox, IngredientCaloriesTextBox,
        //            IngredientFoodGroupComboBox, StepTextBox, RecipesListView, RecipeNameToDeleteTextBox
        public TextBox IngredientNameTextBox { get; set; }
        public TextBox IngredientQuantityTextBox { get; set; }
        public ComboBox IngredientUnitComboBox { get; set; }
        public TextBox IngredientCaloriesTextBox { get; set; }
        public ComboBox IngredientFoodGroupComboBox { get; set; }
        public TextBox StepTextBox { get; set; }
        public ListView RecipesListView { get; set; }
        public TextBox RecipeNameToDeleteTextBox { get; set; }

        // Adds ingredients to the provided recipe based on user input fields.
        public void AddIngredients(Recipe recipe)
        {
            string name = IngredientNameTextBox.Text;
            int quantity;
            if (int.TryParse(IngredientQuantityTextBox.Text, out quantity))
            {
                string unit = IngredientUnitComboBox.SelectedItem?.ToString();
                int calories;
                if (int.TryParse(IngredientCaloriesTextBox.Text, out calories))
                {
                    string foodGroup = IngredientFoodGroupComboBox.SelectedItem?.ToString();
                    recipe.AddIngredient(new Ingredient(name, quantity, unit, calories, foodGroup));
                }
            }
        }

        // Adds a step to the provided recipe based on user input field.
        public void AddSteps(Recipe recipe)
        {
            string step = StepTextBox.Text;
            recipe.AddStep(step);
        }

        // Displays a list of recipes in the RecipesListView.
        public void DisplayRecipes(List<Recipe> recipes)
        {
            RecipesListView.ItemsSource = recipes;
        }

        // Deletes a recipe from the provided list of recipes based on user input.
        public async void DeleteRecipe(List<Recipe> recipes)
        {
            string nameToDelete = RecipeNameToDeleteTextBox.Text;
            Recipe recipeToDelete = recipes.Find(r => r.Name == nameToDelete);
            if (recipeToDelete != null)
            {
                recipes.Remove(recipeToDelete);
                var dialog = new MessageDialog($"Recipe '{nameToDelete}' deleted successfully.");
                await dialog.ShowAsync();
            }
            else
            {
                var dialog = new MessageDialog($"Recipe '{nameToDelete}' not found.");
                await dialog.ShowAsync();
            }
        }

    } // End of class Menu
} // End of namespace Recipe_Prog_Application.Util

/*
Bibliography
Doyle, B., 2016. C# PROGRAMMING: FROM PROBLEM ANALYSIS TO PROGRAM DESIGN. 5th ed. Boston: Cengage.
Farrell, J., 2017. Microsoft® Visual C#® 2017. 7th ed. Boston: Cengage.
Perkins, B., Hammer, J. V. & Reid, J. D., 2017. BEGINNING C# 7 Programming with Visual Studio 2017. Indianapolis: John Wiley & Sons, Inc.
Microsoft. 2024. Copilot-GPT (Version 4). [Large language model] [Image generator]. Available at: www.bing.com [Accessed: 26 june 2024]
*/