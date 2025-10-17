using System;
using System.Diagnostics;
//Made internal class abstract
namespace Connect4Game
{
    internal abstract class Player
    {
           //The color of the game
         public ConsoleColor c;
        public ConsoleColor n;

        protected Player(string name, ConsoleColor color)
        {
            this.Name = name;
            this.Color = color;
            GamePiece = new Piece(color);
        }
        //The player
        protected Player(ConsoleColor n, ConsoleColor c)
        {
            this.n = n;
            this.c = c;
        }
       //Internal information
        internal string Name { get; }

        internal ConsoleColor Color { get; }

        internal Piece GamePiece { get; set; }

        

        internal abstract int ChooseColumn(Board board);
    }
}
