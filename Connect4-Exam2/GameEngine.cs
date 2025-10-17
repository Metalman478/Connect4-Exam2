using System;

namespace Connect4Game
    // Added the general ways the game is supposed to be played, code for the AI and the human
{
    //This class is meant to make the overall interface of the game
    internal class GameEngine
    {
        private Board board;
        private HumanPlayer human;
        private AIPlayer ai;
        private bool humanTurn;
        
        internal GameEngine(HumanPlayer p, AIPlayer a)
        {
            // Shows the board, player and AI
            board = new Board();
            human = p;
            ai = a;
            humanTurn = new Random().Next(2) == 0;
        }

        internal void StartGame()
        {
            Console.WriteLine(humanTurn ? human.Name + " goes first!" : ai.Name + " goes first!");
            bool gameOver = false;

            //Is meant to display humans turn and AIs turn
            while (!gameOver)
            {
                board.Display(human, ai);
                int column;

                if (humanTurn)
                {
                    column = human.ChooseColumn(board);
                }
                else
                {
                    column = ai.ChooseColumn(board);
                }

                if (!board.CanDrop(column))
                {
                    //Telling when one column is full with pieces
                    Utility.DisplayError("That column is full. Try another.");
                    continue;
                }
                //When the player or AI wins
                bool win = board.DropAndCheckWin(column, humanTurn ? (Player)human : (Player)ai);

                if (win)
                {
                    //The display of the game
                    board.Display(human, ai);
                    Player winner = humanTurn ? (Player)human : (Player)ai;
                    Utility.WriteColored(winner.Name + " wins!\n", winner.Color);
                    gameOver = true;
                }
                else if (board.IsFull())
                {
                    board.Display(human, ai);
                    Console.WriteLine("It's a draw!");
                    gameOver = true;
                }
                else
                {
                    humanTurn = !humanTurn;
                }
            }
        }
    }
}
