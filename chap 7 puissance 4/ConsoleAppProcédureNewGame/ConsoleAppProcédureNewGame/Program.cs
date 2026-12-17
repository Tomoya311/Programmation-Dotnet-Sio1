namespace ConsoleAppProcédureNewGame
{
    internal class Program
    {
        static void NewGame(int[,] tab)
        {
            for (int i = 0; i < tab.GetLength(0); i++)
            {
                for (int j = 0; j < tab.GetLength(1); j++)
                {
                    tab[i, j] = 0;
                }
            }
        }
        static char PlayerToChar(int player)
        {
            if (player == 1)
            {
                return 'X';
            }
            else if (player == 2)
            {
                return 'O';
            }
            else
            {
                return ' ';
            }
        }
        static void DisplayGame(int[,] tab)
        {
            Console.WriteLine("+---+---+---+---+---+---+---+");
            for (int i = 0; i < tab.GetLength(0); i++)
            {
                Console.Write("|");
                for (int j = 0; j < tab.GetLength(1); j++)
                {
                    Console.Write("" + PlayerToChar(tab[i, j]) + "  |");
                }
                Console.WriteLine();
                Console.WriteLine("+---+---+---+---+---+---+---+");
            }
            Console.WriteLine("  1   2   3   4   5   6   7");
        }

        static int NextPlayer(int currentPlayer)
        {
            if (currentPlayer == 1)
            {
                return 2;
            }
            else
            {
                return 1;
            }
        }
        static void Main(string[] args)
        {
            int[,] gameTab = new int[6, 7];
            NewGame(gameTab);
            PlayerToChar(1);
            DisplayGame(gameTab);
            int currentPlayer = NextPlayer(1);
        }

       
    }
}
