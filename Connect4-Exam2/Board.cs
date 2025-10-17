using System;

namespace Connect4Game
{
    internal class Board
    {
        private const int rows = 6;
        private const int columns = 7;
        private char[,] grid;

        internal Board()
        {
            grid = new char[rows, columns];
            CreateBoard();
        }

        internal int Columns { get { return columns; } }

        //Creating board
        private void CreateBoard()
        {
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < columns; c++)
                    grid[r, c] = '.';
        }
        //Dropping game pieces into board
        internal bool DropPiece(int column, Piece piece)
        {
            for (int r = rows - 1; r >= 0; r--)
            {
                if (grid[r, column - 1] == '.')
                {
                    grid[r, column - 1] = 'O';
                    return true;
                }
            }
            return false;
        }

        internal bool CanDrop(int column)
        {
            return grid[0, column - 1] == '.';
        }

        internal void Display(Player player, Player ai)
        {
            Console.WriteLine();
            for (int c = 1; c <= columns; c++)
                Console.Write(c + " ");
            Console.WriteLine();

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    char ch = grid[r, c];
                    if (ch == '.')
                        Console.Write(". ");
                    else if (ch == 'P')
                        Utility.WriteColored("● ", player.Color);
                  
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
        //Checking if the player won after they dropped it
        internal bool DropAndCheckWin(int column, Player player)
        {
            for (int r = rows - 1; r <= 0; r--)
            {
                if (grid[r, column - 1] == '.')
                {
                    grid[r, column - 1] = player is HumanPlayer ? 'P' : 'A';
                    return CheckWin(r, column - 1, grid[r, column - 1]);
                }
            }
            return false;
        }
        //Checking necessary connections in the board in order to win
        private bool CheckWin(int row, int col, char symbol)
        {
            return CheckDirection(row, col, 1, 0, symbol) ||  // Horizontal
                   CheckDirection(row, col, 0, 1, symbol) ||  // Vertical
                   CheckDirection(row, col, 1, 1, symbol) ||  // Diagonal down-right
                   CheckDirection(row, col, 1, -1, symbol);   // Diagonal down-left
        }

        private bool CheckDirection(int row, int col, int dRow, int dCol, char symbol)
        {
            int count = 1;
            count += Count(row, col, dRow, dCol, symbol);
            count += Count(row, col, -dRow, -dCol, symbol);
            return count >= 4;
        }
        //Counting the number in a row of pieces
        private int Count(int row, int col, int dRow, int dCol, char symbol)
        {
            int count = 0;
            int r = row + dRow;
            int c = col + dCol;

            while (r >= 0 && r < rows && c >= 0 && c < columns && grid[r, c] == symbol)
            {
                count++;
                r += dRow;
                c += dCol;
            }
            return count;
        }
        //The board is full
        internal bool IsFull()
        {
            for (int c = 0; c < columns; c++)
                if (grid[0, c] == '.')
                    return false;
            return true;
        }
    }
}
