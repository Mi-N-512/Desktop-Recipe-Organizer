using Recipe_Prog_Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Windows.UI.Popups;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace Recipe_Prog_Application
{
    public sealed partial class MainPage : Page
    {
        private List<Recipe> recipes = new List<Recipe>();
        private Recipe currentRecipe;

        public MainPage()
        {
            this.InitializeComponent();
            InitializeUI();
        }

        // Variables: recipes, currentRecipe

        // Initialize UI components
        private void InitializeUI()
        {
            UpdateRecipeListView();
        }

        // Add ingredients to the current recipe
        private async void AddIngredients_Click(object sender, RoutedEventArgs e)
        {
            if (currentRecipe == null)
            {
                currentRecipe = new Recipe("");
                recipes.Add(currentRecipe);
            }

            string name = IngredientNameTextBox.Text;
            if (int.TryParse(IngredientQuantityTextBox.Text, out int quantity) &&
                int.TryParse(IngredientCaloriesTextBox.Text, out int calories))
            {
                string unit = (IngredientUnitComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
                string foodGroup = (IngredientFoodGroupComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
                var ingredient = new Ingredient(name, quantity, unit, calories, foodGroup);
                currentRecipe.AddIngredient(ingredient);

                await ShowMessageDialog($"{name}\t{quantity} {unit} {calories} {foodGroup}");
                ClearIngredientFields();
            }
            else
            {
                await ShowMessageDialog("Please enter valid quantity and calories (must be whole numbers).");
            }
        }

        // Add steps to the current recipe
        private async void AddSteps_Click(object sender, RoutedEventArgs e)
        {
            if (currentRecipe == null)
            {
                currentRecipe = new Recipe("");
                recipes.Add(currentRecipe);
            }

            string step = StepTextBox.Text;
            if (!string.IsNullOrWhiteSpace(step))
            {
                currentRecipe.AddStep(step);
                await ShowMessageDialog("Methodology added.");
                StepTextBox.Text = string.Empty;
            }
            else
            {
                await ShowMessageDialog("Please enter a valid methodology description.");
            }
        }

        // Save the current recipe
        private async void OnSaveRecipeClick(object sender, RoutedEventArgs e)
        {
            if (currentRecipe == null)
            {
                await ShowMessageDialog("Please enter ingredients and methodologies before saving the recipe.");
                return;
            }

            string recipeName = RecipeNameTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(recipeName))
            {
                await ShowMessageDialog("Please enter a recipe name before saving.");
                return;
            }

            currentRecipe.Name = recipeName;

            if (currentRecipe.TotalCalories > 300)
            {
                await ShowMessageDialog("Warning: This recipe exceeds 300 calories.");
            }

            await ShowRecipeDetails(currentRecipe);

            currentRecipe = null;
            ClearIngredientFields();
            UpdateRecipeListView();
        }

        // Delete the recipe with the specified name
        private async void SubmitDeleteButton_Click(object sender, RoutedEventArgs e)
        {
            string recipeNameToDelete = RecipeNameToDeleteTextBox.Text;
            var recipeToDelete = recipes.FirstOrDefault(r => r.Name.Equals(recipeNameToDelete, StringComparison.OrdinalIgnoreCase));

            if (recipeToDelete != null)
            {
                recipes.Remove(recipeToDelete);
                await ShowMessageDialog($"Recipe '{recipeToDelete.Name}' deleted.");
                UpdateRecipeListView();
            }
            else
            {
                await ShowMessageDialog($"Recipe '{recipeNameToDelete}' not found.");
            }

            RecipeNameToDeleteTextBox.Text = string.Empty;
        }

        // Display the recipe with the specified name
        private void SubmitDisplayButton_Click(object sender, RoutedEventArgs e)
        {
            string recipeNameToDisplay = RecipeNameToShowTextBox.Text;
            var selectedRecipe = recipes.FirstOrDefault(r => r.Name.Equals(recipeNameToDisplay, StringComparison.OrdinalIgnoreCase));

            if (selectedRecipe != null)
            {
                DisplayRecipeDetails(selectedRecipe);
            }
        }

        // Scale the recipe based on the selected scale option
        private async void SubmitScaleButton_Click(object sender, RoutedEventArgs e)
        {
            string recipeNameToScale = RecipeNameToShowTextBox.Text;
            var selectedRecipe = recipes.FirstOrDefault(r => r.Name.Equals(recipeNameToScale, StringComparison.OrdinalIgnoreCase));

            if (selectedRecipe != null)
            {
                var scaledRecipe = selectedRecipe.Clone();  // Clone the original recipe
                string scaleOption = (ScaleRecipeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

                if (scaleOption == "Half")
                {
                    scaledRecipe.Scale(0.5);
                }
                else if (scaleOption == "Double")
                {
                    scaledRecipe.Scale(2);
                }
                else if (scaleOption == "Triple")
                {
                    scaledRecipe.Scale(3);
                }

                scaledRecipe.Name += $" ({scaleOption.ToLower()})";
                recipes.Add(scaledRecipe);
                await ShowMessageDialog($"Recipe '{scaledRecipe.Name}' created by scaling.");

                UpdateRecipeListView(); // Update UI to reflect the new recipe list
                DisplayRecipeDetails(scaledRecipe); // Display details of the scaled recipe
            }
        }

        // Display the recipe details when double-clicked
        private async void RecipesListView_DoubleTapped(object sender, Windows.UI.Xaml.Input.DoubleTappedRoutedEventArgs e)
        {
            if (RecipesListView.SelectedItem is Recipe selectedRecipe)
            {
                await ShowRecipeDetails(selectedRecipe);
            }
        }

        // Filter recipes by ingredient name
        private async void SubmitFilterNameButton_Click(object sender, RoutedEventArgs e)
        {
            string filterName = FilterNameTextBox.Text.Trim();
            if (!string.IsNullOrWhiteSpace(filterName))
            {
                var filteredRecipes = recipes.Where(r => r.Ingredients.Any(i => i.Name.Contains(filterName, StringComparison.OrdinalIgnoreCase))).ToList();
                await ShowFilteredRecipes(filteredRecipes);
            }
            else
            {
                await ShowMessageDialog("Please enter a valid ingredient name to filter.");
            }
        }

        // Filter recipes by food group
        private async void SubmitFilterCategoryButton_Click(object sender, RoutedEventArgs e)
        {
            string foodGroup = (IngredientFoodGroupFilterComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
            if (!string.IsNullOrWhiteSpace(foodGroup))
            {
                var filteredRecipes = recipes.Where(r => r.Ingredients.Any(i => i.FoodGroup.Equals(foodGroup, StringComparison.OrdinalIgnoreCase))).ToList();
                await ShowFilteredRecipes(filteredRecipes);
            }
            else
            {
                await ShowMessageDialog("Please select a valid food group to filter.");
            }
        }

        // Filter recipes by calorie count
        private async void SubmitFilterButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(FilterCalorieTextBox.Text, out int maxCalories))
            {
                var filteredRecipes = recipes.Where(r => r.TotalCalories <= maxCalories).ToList();
                await ShowFilteredRecipes(filteredRecipes);
            }
            else
            {
                await ShowMessageDialog("Please enter a valid calorie value (must be a whole number).");
            }
        }

        // Show filtered recipes in a message dialog
        private async System.Threading.Tasks.Task ShowFilteredRecipes(List<Recipe> filteredRecipes)
        {
            if (filteredRecipes.Any())
            {
                var message = string.Join(Environment.NewLine, filteredRecipes.Select(r => r.Name));
                await ShowMessageDialog($"Filtered Recipes:\n{message}");
            }
            else
            {
                await ShowMessageDialog("No recipes match the filter criteria.");
            }
        }

        // Update the ListView to display the recipes in alphabetical order
        private void UpdateRecipeListView()
        {
            RecipesListView.ItemsSource = recipes.OrderBy(r => r.Name).ToList();
        }

        // Display recipe details in the middle content area
        private void DisplayRecipeDetails(Recipe recipe)
        {
            MainText.Text = $"Recipe: {recipe.Name}\nTotal Calories: {recipe.TotalCalories}\n\nIngredients:\n";
            for (int i = 0; i < recipe.Ingredients.Count; i++)
            {
                var ingredient = recipe.Ingredients[i];
                MainText.Text += $"{i + 1}. {ingredient.Name}\t{ingredient.Quantity} {ingredient.Unit} {ingredient.Calories} {ingredient.FoodGroup}\n";
            }
            MainText.Text += "\nMethodology:\n";
            for (int i = 0; i < recipe.Steps.Count; i++)
            {
                MainText.Text += $"{i + 1}. {recipe.Steps[i]}\n";
            }
        }

        // Show the recipe details in a message dialog
        private async System.Threading.Tasks.Task ShowRecipeDetails(Recipe recipe)
        {
            var message = $"Recipe: {recipe.Name}\nTotal Calories: {recipe.TotalCalories}\n\nIngredients:\n";
            for (int i = 0; i < recipe.Ingredients.Count; i++)
            {
                var ingredient = recipe.Ingredients[i];
                message += $"{i + 1}. {ingredient.Name}\t{ingredient.Quantity} {ingredient.Unit} {ingredient.Calories} {ingredient.FoodGroup}\n";
            }
            message += "\nMethodology:\n";
            for (int i = 0; i < recipe.Steps.Count; i++)
            {
                message += $"{i + 1}. {recipe.Steps[i]}\n";
            }

            var dialog = new MessageDialog(message, $"Recipe Details: {recipe.Name}");
            await dialog.ShowAsync();
        }

        // Show a message dialog with a given message
        private async System.Threading.Tasks.Task ShowMessageDialog(string message)
        {
            var dialog = new MessageDialog(message);
            await dialog.ShowAsync();
        }

        // Clear ingredient input fields
        private void ClearIngredientFields()
        {
            IngredientNameTextBox.Text = string.Empty;
            IngredientQuantityTextBox.Text = string.Empty;
            IngredientUnitComboBox.SelectedItem = null;
            IngredientCaloriesTextBox.Text = string.Empty;
            IngredientFoodGroupComboBox.SelectedItem = null;
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Exit();
        }

        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            MainText.Text = "Welcome to the Recipe Creator App";
        }
    }
}

/*
Bibliography
Doyle, B., 2016. C# PROGRAMMING: FROM PROBLEM ANALYSIS TO PROGRAM DESIGN. 5th ed. Boston: Cengage.
Farrell, J., 2017. Microsoft® Visual C#® 2017. 7th ed. Boston: Cengage.
Perkins, B., Hammer, J. V. & Reid, J. D., 2017. BEGINNING C# 7 Programming with Visual Studio 2017. Indianapolis: John Wiley & Sons, Inc.
Microsoft. 2024. Copilot-GPT (Version 4). [Large language model] [Image generator]. Available at: www.bing.com [Accessed: 26 june 2024]
*/