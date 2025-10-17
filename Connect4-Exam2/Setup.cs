using System;

namespace Connect4Game
{
    //The rules to the game and the general necessities
    internal class Setup
    {
        //Menu screen
        internal void Welcome()
        {
            Console.Clear();
            Console.WriteLine("=== CONNECT 4 ===");
            Console.WriteLine("Welcome!");
            Console.WriteLine();
        }
        //Rules
        internal void ShowRules()
        {
            Console.WriteLine("Rules:");
            Console.WriteLine("Drop your piece into a numbered column.");
            Console.WriteLine("First to connect 4 horizontally, vertically, or diagonally wins!");
            Console.WriteLine();
        }
        //Creating human player
        internal HumanPlayer CreateHumanPlayer()
        {
            string name = Utility.GetValidText("Enter your name: ");
            ConsoleColor color = Utility.GetColorFromUser("Choose your color");
            return new HumanPlayer(name, color);
        }
        //Creating AI player
        internal AIPlayer CreateAIPlayer()
        {
            ConsoleColor aiColor = ConsoleColor.Yellow;
            return new AIPlayer("Computer", aiColor);
        }
    }
}
