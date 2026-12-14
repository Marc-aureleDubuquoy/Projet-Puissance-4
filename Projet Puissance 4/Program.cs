namespace Projet_Puissance_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] gameTab = new int[6, 7];
            NewGame(gameTab);
            int player = 1;

            while (true)
            {
                Console.Write($"Joueur {player}, choisissez une colonne (1-{gameTab.GetLength(1)}) : ");
                string? input = Console.ReadLine();
                if (input == null)
                {
                    break;
                }

                if (!int.TryParse(input, out int colonne) || colonne < 1 || colonne > gameTab.GetLength(1))
                {
                    Console.WriteLine("Veuillez choisir un numéro de colonne valide.");
                    continue;
                }

                colonne--;
                if (IsFull(gameTab, colonne))
                {
                    Console.WriteLine("Cette colonne est pleine. Choisissez-en une autre.");
                    continue;
                }

                PlayColumn(gameTab, colonne, player);
                DisplayGame(gameTab);
                if (VerticalAlign(gameTab) || HorizontalAlign(gameTab) ||
                    DiagonaleDroiteAlign(gameTab) || DiagonaleGaucheAlign(gameTab))
                {
                    Console.WriteLine($"Le joueur {player} a gagné !");
                    break;
                }
                player = NextPlayer(player);
            }
        }

        static void DisplayGame(int[,] tab)
        {
            for (int i = 0; i < tab.GetLength(0); i++)
            {
                DisplaySeparator(tab.GetLength(1));
                for (int j = 0; j < tab.GetLength(1); j++)
                {
                    Console.Write("| " + PlayerToChar(tab[i, j]) + " ");
                }
                Console.WriteLine("|");
            }
            DisplaySeparator(tab.GetLength(1));
            for (int j = 0; j < tab.GetLength(1); j++)
            {
                Console.Write("| " + (j + 1) + " ");
            }
            Console.WriteLine("|");
        }

        static void DisplaySeparator(int columnCount)
        {
            for (int j = 0; j < columnCount; j++)
            {
                Console.Write("+---");
            }
            Console.WriteLine("+");
        }

        static void NewGame(int[,] tab)
        {
            for (int i = 0; i < tab.GetLength(0); i++)
            {
                for (int j = 0; j < tab.GetLength(1); j++)
                {
                    tab[i, j] = 0;
                }
            }
            DisplayGame(tab);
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
        static int NextPlayer(int player)
        {
            if (player == 1)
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
            for (int column = 0; column < gameTab.GetLength(1); column++)
            {
                for (int row = 0; row <= gameTab.GetLength(0) - 4; row++)
                {
                    int player = gameTab[row, column];
                    if (player != 0 &&
                        gameTab[row + 1, column] == player &&
                        gameTab[row + 2, column] == player &&
                        gameTab[row + 3, column] == player)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        static bool HorizontalAlign(int[,] gameTab)
        {
            for (int row = 0; row < gameTab.GetLength(0); row++)
            {
                for (int column = 0; column <= gameTab.GetLength(1) - 4; column++)
                {
                    int player = gameTab[row, column];
                    if (player != 0 &&
                        gameTab[row, column + 1] == player &&
                        gameTab[row, column + 2] == player &&
                        gameTab[row, column + 3] == player)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        static bool DiagonaleDroiteAlign(int[,] gameTab)
        {
            for (int row = 3; row < gameTab.GetLength(0); row++)
            {
                for (int column = 0; column <= gameTab.GetLength(1) - 4; column++)
                {
                    int player = gameTab[row, column];
                    if (player != 0 &&
                        gameTab[row - 1, column + 1] == player &&
                        gameTab[row - 2, column + 2] == player &&
                        gameTab[row - 3, column + 3] == player)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        static bool DiagonaleGaucheAlign(int[,] gameTab)
        {
            for (int row = 3; row < gameTab.GetLength(0); row++)
            {
                for (int column = 3; column < gameTab.GetLength(1); column++)
                {
                    int player = gameTab[row, column];
                    if (player != 0 &&
                        gameTab[row - 1, column - 1] == player &&
                        gameTab[row - 2, column - 2] == player &&
                        gameTab[row - 3, column - 3] == player)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        static bool Win(int[,] gameTab)
        {
            return VerticalAlign(gameTab) || HorizontalAlign(gameTab) ||
                   DiagonaleDroiteAlign(gameTab) || DiagonaleGaucheAlign(gameTab);
        }
    }
}
