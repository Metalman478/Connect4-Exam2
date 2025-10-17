using System.Xml.Linq;

namespace Connect4Game
{
    internal class HumanPlayer : Player
    {
        //Color to the game
        internal HumanPlayer(string PlayerName, ConsoleColor color) : base(PlayerName, color) { }

        internal override int ChooseColumn(Board board)
        {
            return Utility.GetValidNumber(Name + ", choose a column (1-" + board.Columns + "): ", 1, board.Columns);
        }
    }
}
