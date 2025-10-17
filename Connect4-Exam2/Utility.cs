using System;
//Internal static ConsoleColor GetColorFromUser(string prompt), internal static int

namespace Connect4Game
{
    internal static class  Utility
    {
        internal static void DisplayError(string message)
        {
            //Tells the background color
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        internal static string GetValidText(string prompt)
        {
            string input = "";
            do
            {
                //Prompt for no emptiness
                Console.WriteLine(prompt);
                input = Console.ReadLine().Trim();
                if (string.IsNullOrWhiteSpace(input))
                    DisplayError("Input cannot be empty.");
            } while (string.IsNullOrWhiteSpace(input));
            return input;
        }

        internal static ConsoleColor GetColorFromUser(string prompt)
        {
            
            while (true)
            {
                //The colors of the game
                Console.Write(prompt + " (RED, YELLOW, BLUE, GREEN, WHITE): ");
                string input = Console.ReadLine().Trim().ToUpper();
                try
                {
                    return (ConsoleColor)Enum.Parse(typeof(ConsoleColor), input, true);
                }
                catch
                {
                    DisplayError("Invalid color. Try again.");
                }
            }
        }

        //The number part telling you where everything is meant to be like the numbers
        internal static int GetValidNumber(string prompt, int min, int max)
        {
            int value = 0;
            bool valid = false;
            do
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                try
                {
                    value = int.Parse(input);
                    if (value >= min && value <= max)
                        valid = true;
                    else
                        DisplayError("Number must be between " + min + " and " + max + ".");
                }
                catch
                {
                    DisplayError("Please enter a valid number.");
                }
            } while (!valid);
            return value;
        }
        //Color in detail of what is in color and what isn't
        internal static void WriteColored(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.Write(text);
            Console.ResetColor();
        }
    }
}
