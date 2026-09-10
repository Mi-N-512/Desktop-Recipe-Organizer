using Recipe_Prog_Application.Models;
using System;
using Windows.UI.Popups;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;

namespace Recipe_Prog_Application.Util
{
    public class ScalingHandler
    {
        // Scales the quantities of ingredients in the recipe by the given scaleFactor.
        public void ScaleRecipe(Recipe recipe, int scaleFactor)
        {
            foreach (var ingredient in recipe.Ingredients)
            {
                ingredient.Quantity *= scaleFactor;
            }
        }

        // Displays the scaling menu popup for the current recipe.
        // Shows an error message if no recipe is provided.
        public async void DisplayScalingMenu(Recipe currentRecipe, Popup scalingMenuPopup)
        {
            if (currentRecipe == null)
            {
                var dialog = new MessageDialog("Please create a recipe first.");
                await dialog.ShowAsync();
                return;
            }

            scalingMenuPopup.IsOpen = true;
        }

        // Handles the scaling menu option click event.
        // Scales the current recipe based on the selected scale factor.
        // Closes the scaling menu popup after scaling.
        public void ScalingMenuOption_Click(object sender, RoutedEventArgs e, Recipe currentRecipe, Popup scalingMenuPopup)
        {
            var button = sender as Button;
            double scale = double.Parse(button.Tag.ToString());

            ScaleRecipe(currentRecipe, (int)scale);
            currentRecipe.DisplayRecipe();  // Ensure this method is called

            scalingMenuPopup.IsOpen = false;
        }

        // Closes the scaling menu popup.
        public void CloseScalingMenu(object sender, RoutedEventArgs e, Popup scalingMenuPopup)
        {
            scalingMenuPopup.IsOpen = false;
        }

    } // End of class ScalingHandler
} // End of namespace Recipe_Prog_Application.Util

/*
Bibliography
Doyle, B., 2016. C# PROGRAMMING: FROM PROBLEM ANALYSIS TO PROGRAM DESIGN. 5th ed. Boston: Cengage.
Farrell, J., 2017. Microsoft® Visual C#® 2017. 7th ed. Boston: Cengage.
Perkins, B., Hammer, J. V. & Reid, J. D., 2017. BEGINNING C# 7 Programming with Visual Studio 2017. Indianapolis: John Wiley & Sons, Inc.
Microsoft. 2024. Copilot-GPT (Version 4). [Large language model] [Image generator]. Available at: www.bing.com [Accessed: 26 june 2024]
*/