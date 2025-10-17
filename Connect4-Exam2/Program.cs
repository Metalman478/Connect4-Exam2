using System;

namespace Connect4Game
{
    //Made a setup on this piece
    internal class Program 
    {
        private static object engine;
        static void Main(string[] args)
        {
            try
            {
                Setup setup = new Setup();
                setup.Welcome();
                setup.ShowRules();

                HumanPlayer player = setup.CreateHumanPlayer();
                AIPlayer ai = setup.CreateAIPlayer();


                object value = engine.StartGame();
               
            }
            catch (Exception ex)
            {
                Utility.DisplayError("An unexpected error occurred: " + ex.Message);
            }
        }
    }
}
