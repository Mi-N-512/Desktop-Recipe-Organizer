using System;

namespace Recipe_Prog_Application.Util
{
    public class ExceptionHandler
    {
        // Handles exceptions by printing the error message to the console.
        public static void HandleException(Exception ex)
        {
            // Implement your exception handling logic here
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    } // End of class ExceptionHandler
} // End of namespace Recipe_Prog_Application.Util

/*
Bibliography
Doyle, B., 2016. C# PROGRAMMING: FROM PROBLEM ANALYSIS TO PROGRAM DESIGN. 5th ed. Boston: Cengage.
Farrell, J., 2017. Microsoft® Visual C#® 2017. 7th ed. Boston: Cengage.
Perkins, B., Hammer, J. V. & Reid, J. D., 2017. BEGINNING C# 7 Programming with Visual Studio 2017. Indianapolis: John Wiley & Sons, Inc.
Microsoft. 2024. Copilot-GPT (Version 4). [Large language model] [Image generator]. Available at: www.bing.com [Accessed: 26 june 2024]
*/