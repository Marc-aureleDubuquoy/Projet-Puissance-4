namespace Projet_Puissance_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] gameTab = new int[6, 7];
            NewGame(gameTab);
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
    }
}
