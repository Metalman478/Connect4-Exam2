using System;
using System.Xml.Linq;

//I added ConsoleColor to this and made private Random random
class AIPlayer;
namespace Connect4Game
{
    internal class AIPlayer : Player
    {
        private Random random;

        private static new ConsoleColor c;

        private static new ConsoleColor n;

        private static ConsoleColor g;
        public AIPlayer(string name, ConsoleColor color) : base(name, color)
        {

            random = new Random();
        }
            
    
      internal AIPlayer() : base(n, c);
    internal override int ChooseColumn(Board board)
        {
            int column;
            do
            {
                column = random.Next(1, board.Columns + 1);
            } while (!board.CanDrop(column));
            Console.WriteLine(Name + " chooses column " + column);
            return column;
        }
    }
}

