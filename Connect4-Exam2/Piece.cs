using System;

namespace Connect4Game
{
    internal class Piece
    {
        //The two sets of pieces and their general colr
        private ConsoleColor color;

        internal ConsoleColor PieceColor
        {
            get { return color; }
        }
        //The pieces that are in the board
        internal Piece()
        {
           int PieceColor = (int)color;
        }
        //The pieces that are out of the board
        public Piece(ConsoleColor color)
        {
            this.color = color;
        }

        internal void Display()
        {
            Utility.WriteColored("●", PieceColor);
        }
    }
}
