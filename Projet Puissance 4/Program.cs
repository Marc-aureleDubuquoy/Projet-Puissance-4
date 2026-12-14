namespace Projet_Puissance_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int rowCount = 6;
            const int columnCount = 7;
            int[,] gameTab = new int[rowCount, columnCount];
            int player1Wins = 0;
            int player2Wins = 0;
            bool playAgain;

            do
            {
                NewGame(gameTab);
                int player = 1;
                bool roundFinished = false;

                while (!roundFinished)
                {
                    Console.Write($"Joueur {player}, choisissez une colonne (1-{gameTab.GetLength(1)}) : ");
                    string? input = Console.ReadLine();
                    if (input == null)
                    {
                        return;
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
                    if (Win(gameTab))
                    {
                        Console.WriteLine($"Le joueur {player} a gagné !");
                        if (player == 1)
                        {
                            player1Wins++;
                        }
                        else
                        {
                            player2Wins++;
                        }
                        roundFinished = true;
                    }
                    else if (IsGridFull(gameTab))
                    {
                        Console.WriteLine("Match nul : la grille est pleine.");
                        roundFinished = true;
                    }
                    else
                    {
                        player = NextPlayer(player);
                    }
                }

                Console.WriteLine($"Score : Joueur 1 = {player1Wins} | Joueur 2 = {player2Wins}");
                while (true)
                {
                    Console.Write("Voulez-vous faire une revanche ? (o/n) : ");
                    string? answer = Console.ReadLine();
                    if (answer == null)
                    {
                        return;
                    }

                    answer = answer.Trim();
                    if (answer.Equals("o", StringComparison.OrdinalIgnoreCase) ||
                        answer.Equals("oui", StringComparison.OrdinalIgnoreCase))
                    {
                        playAgain = true;
                        break;
                    }
                    if (answer.Equals("n", StringComparison.OrdinalIgnoreCase) ||
                        answer.Equals("non", StringComparison.OrdinalIgnoreCase))
                    {
                        playAgain = false;
                        break;
                    }
                    Console.WriteLine("Répondez par o (oui) ou n (non).");
                }
            } while (playAgain);
        }

        static void DisplayGame(int[,] tab)
        {
            for (int i = 0; i < tab.GetLength(0); i++)
            {
                DisplaySeparator(tab.GetLength(1));
                for (int j = 0; j < tab.GetLength(1); j++)
                {
                    int player = tab[i, j];
                    Console.Write("| ");
                    if (player == 1)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                    }
                    else if (player == 2)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                    }
                    Console.Write(PlayerToChar(player));
                    Console.ResetColor();
                    Console.Write(" ");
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

        static bool IsGridFull(int[,] tab)
        {
            for (int column = 0; column < tab.GetLength(1); column++)
            {
                if (!IsFull(tab, column))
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
