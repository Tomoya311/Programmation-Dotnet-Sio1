namespace ConsoleAppPuissance4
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
                    Console.Write(" " + PlayerToChar(tab[i, j]) + " |");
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

        static bool IsFull(int[,] tab, int colonne)
        {
            for (int i = 0; i < tab.GetLength(0); i++)
            {
                if (tab[i, colonne] == 0)
                {
                    return false;
                }
            }
            return true;
        }

        static void PlayColumn(int[,] tab, int colonne, int player)
        {
            for (int i = tab.GetLength(0) - 1; i >= 0; i--)
            {
                if (tab[i, colonne] == 0)
                {
                    tab[i, colonne] = player;
                    break;
                }
            }
        }
        static void Main(string[] args)
        {
            int[,] gameTab = new int[6, 7];
            NewGame(gameTab);
            PlayerToChar(1);
            gameTab[5, 0] = 2;
            DisplayGame(gameTab);
            int currentPlayer = NextPlayer(1);
            IsFull(gameTab, 0);
        }

       
    }
}
