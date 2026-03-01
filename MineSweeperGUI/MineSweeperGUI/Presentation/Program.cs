using MineSweeperGUI;
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MinesweeperGame
{
    class Program
    {
        [DllImport("kernel32.dll")]
        static extern bool AllocConsole();

        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());

            // RunConsoleGame();
        }

        static void RunConsoleGame()
        {
            AllocConsole(); // attach a console window

            // Board configuration
            int rows = 8;
            int cols = 8;
            int mines = 5;

            // Create the game service
            MinesweeperService game = new MinesweeperService(rows, cols, mines);

            // Controls the main game loop
            bool gameRunning = true;

            // Tracks whether the player has unlocked the reward
            bool rewardAvailable = false;

            // Main game loop
            while (gameRunning)
            {
                // Clear screen and display the board
                Console.Clear();
                PrintBoard(game.Board);

                // Check for win condition
                string gameState = game.DetermineGameState();
                if (gameState == "won")
                {
                    Console.WriteLine("Congratulations! You've cleared the minefield!");
                    break;
                }

                // Display player options
                Console.WriteLine("Choose an action:");
                Console.WriteLine("1 - Visit a cell");
                Console.WriteLine("2 - Flag or unflag a cell");
                Console.WriteLine("3 - Use reward");
                Console.Write("Enter your choice (1-3): ");
                string choice = Console.ReadLine();

                // Reward usage does not need coordinates
                if (choice == "3")
                {
                    if (!rewardAvailable)
                    {
                        Console.WriteLine("Reward not found.");
                        Console.ReadKey();
                    }
                    else
                    {
                        Console.WriteLine("You won 100 coins!");
                        rewardAvailable = false;
                        Console.ReadKey();
                    }
                    continue;
                }

                int col, row;

                // Get row and column
                try
                {
                    Console.Write("Enter column: ");
                    col = int.Parse(Console.ReadLine());

                    Console.Write("Enter row: ");
                    row = int.Parse(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("Invalid input. Press any key to try again.");
                    Console.ReadKey();
                    continue;
                }

                switch (choice)
                {
                    case "1":
                        // Visit a cell
                        bool hitMine = game.RevealCell(row, col);

                        if (hitMine)
                        {
                            Console.Clear();
                            PrintBoard(game.Board, true);
                            Console.WriteLine("BOOM! You hit a mine. Game over.");
                            gameRunning = false;
                        }
                        else
                        {
                            // Check for reward
                            if (game.Board.Grid[row - 1, col - 1].IsReward)
                            {
                                rewardAvailable = true;
                                Console.WriteLine("You won 100 coins!");
                                Console.ReadKey();
                            }
                        }
                        break;

                    case "2":
                        // Flag or unflag a cell
                        game.ToggleFlag(row, col);
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Press any key to try again.");
                        Console.ReadKey();
                        break;
                }
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        // Displays the board in the console
        static void PrintBoard(BoardModel board, bool revealAll = false)
        {
            Console.Write("    ");
            for (int c = 0; c < board.Columns; c++)
            {
                Console.Write(" " + (c + 1) + "  ");
            }
            Console.WriteLine();

            Console.Write("   ");
            for (int c = 0; c < board.Columns; c++)
            {
                Console.Write("+---");
            }
            Console.WriteLine("+");

            for (int r = 0; r < board.Rows; r++)
            {
                Console.Write((r + 1).ToString().PadLeft(2) + " |");

                for (int c = 0; c < board.Columns; c++)
                {
                    Cell cell = board.Grid[r, c];

                    if (revealAll)
                        cell.IsRevealed = true;

                    string content;

                    if (!cell.IsRevealed)
                        content = cell.IsFlagged ? "F" : "#";
                    else if (cell.IsMine)
                        content = "*";
                    else if (cell.IsReward)
                        content = "$";
                    else
                        content = cell.AdjacentMines > 0 ? cell.AdjacentMines.ToString() : " ";

                    Console.Write(" " + content + " |");
                }

                Console.WriteLine();

                Console.Write("   ");
                for (int c = 0; c < board.Columns; c++)
                {
                    Console.Write("+---");
                }
                Console.WriteLine("+");
            }

            Console.WriteLine();
        }
    }
}
