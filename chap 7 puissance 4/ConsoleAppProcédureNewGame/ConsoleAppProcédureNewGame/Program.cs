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

        static bool VerticalAlign(int[,] gameTab)
        {
            for (int i = 0; i < gameTab.GetLength(0) - 3; i++)
            {
                for (int j = 0; j < gameTab.GetLength(1); j++)
                {
                    if (gameTab[i, j] != 0 &&
                        gameTab[i, j] == gameTab[i + 1, j] &&
                        gameTab[i, j] == gameTab[i + 2, j] &&
                        gameTab[i, j] == gameTab[i + 3, j])
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        static bool HorizontalAlign(int[,] gameTab)
        {
            for (int i = 0; i < gameTab.GetLength(0); i++)
            {
                for (int j = 0; j < gameTab.GetLength(1) - 3; j++)
                {
                    if (gameTab[i, j] != 0 &&
                        gameTab[i, j] == gameTab[i, j + 1] &&
                        gameTab[i, j] == gameTab[i, j + 2] &&
                        gameTab[i, j] == gameTab[i, j + 3])
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        static bool DiagonalAlign(int[,] gameTab)
        {
            for (int i = 0; i < gameTab.GetLength(0) - 3; i++)
            {
                for (int j = 0; j < gameTab.GetLength(1) - 3; j++)
                {
                    if (gameTab[i, j] != 0 &&
                        gameTab[i, j] == gameTab[i + 1, j + 1] &&
                        gameTab[i, j] == gameTab[i + 2, j + 2] &&
                        gameTab[i, j] == gameTab[i + 3, j + 3])
                    {
                        return true;
                    }
                }
            }
            for (int i = 3; i < gameTab.GetLength(0); i++)
            {
                for (int j = 0; j < gameTab.GetLength(1) - 3; j++)
                {
                    if (gameTab[i, j] != 0 &&
                        gameTab[i, j] == gameTab[i - 1, j + 1] &&
                        gameTab[i, j] == gameTab[i - 2, j + 2] &&
                        gameTab[i, j] == gameTab[i - 3, j + 3])
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        static bool Win(int[,] gameTab)
        {
            return VerticalAlign(gameTab) || HorizontalAlign(gameTab) || DiagonalAlign(gameTab);
        }
        static void Main(string[] args)
        {
            int[,] gameTab = new int[6, 7];
            NewGame(gameTab);
            PlayerToChar(1);
            //gameTab[4, 3] = 2;
            DisplayGame(gameTab);
            int currentPlayer = NextPlayer(2);
            IsFull(gameTab, 0);
            PlayColumn(gameTab, 0, currentPlayer);
            VerticalAlign(gameTab);
            HorizontalAlign(gameTab);
            DiagonalAlign(gameTab);
            Win(gameTab);

            do
            {
                Console.WriteLine("Joueur " + currentPlayer + ", choisissez une colonne (1-7) :");
                int colonne = Convert.ToInt32(Console.ReadLine()) - 1;
                if (colonne < 0 || colonne >= gameTab.GetLength(1))
                {
                    Console.WriteLine("Colonne invalide. Veuillez choisir une colonne entre 1 et 7.");
                    continue;
                }
                if (IsFull(gameTab, colonne))
                {
                    Console.WriteLine("Cette colonne est pleine. Veuillez choisir une autre colonne.");
                    continue;
                }
                PlayColumn(gameTab, colonne, currentPlayer);
                DisplayGame(gameTab);
                if (Win(gameTab))
                {
                    Console.WriteLine("Félicitations ! Le joueur " + currentPlayer + " a gagné !");
                    break;
                }
                currentPlayer = NextPlayer(currentPlayer);
            } while (true);
        }

       
    }
}
