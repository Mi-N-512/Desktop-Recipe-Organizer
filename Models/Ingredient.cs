namespace Recipe_Prog_Application.Models
{
    public class Ingredient
    {
        // Variables: Name, Quantity, Unit, Calories, FoodGroup
        public string Name { get; set; }
        public int Quantity { get; set; }
        public string Unit { get; set; }
        public int Calories { get; set; }
        public string FoodGroup { get; set; }

        // Constructor initializes an Ingredient object with specified properties.
        public Ingredient(string name, int quantity, string unit, int calories, string foodGroup)
        {
            Name = name;
            Quantity = quantity;
            Unit = unit;
            Calories = calories;
            FoodGroup = foodGroup;
        }

    } // End of class Ingredient
} // End of namespace Recipe_Prog_Application.Models

/*
Bibliography
Doyle, B., 2016. C# PROGRAMMING: FROM PROBLEM ANALYSIS TO PROGRAM DESIGN. 5th ed. Boston: Cengage.
Farrell, J., 2017. Microsoft® Visual C#® 2017. 7th ed. Boston: Cengage.
Perkins, B., Hammer, J. V. & Reid, J. D., 2017. BEGINNING C# 7 Programming with Visual Studio 2017. Indianapolis: John Wiley & Sons, Inc.
Microsoft. 2024. Copilot-GPT (Version 4). [Large language model] [Image generator]. Available at: www.bing.com [Accessed: 26 june 2024]
*/
