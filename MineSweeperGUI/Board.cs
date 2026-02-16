using System;

namespace MineSweeperGUI

{
    public class Board
    {
        public int Rows { get; }
        public int Columns { get; }
        public int MineCount { get; }
        public Cell[,] Grid { get; }

        private Random rand = new Random();

        public Board(int rows, int columns, int mineCount)
        {
            Rows = rows;
            Columns = columns;
            MineCount = mineCount;
            Grid = new Cell[Rows, Columns];

            InitializeBoard();
            PlaceMines();
            PlaceReward();
            CalculateAdjacentMines();
        }

        private void InitializeBoard()
        {
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Columns; c++)
                {
                    Grid[r, c] = new Cell();
                }
            }
        }

        private void PlaceMines()
        {
            int placedMines = 0;
            while (placedMines < MineCount)
            {
                int r = rand.Next(Rows);
                int c = rand.Next(Columns);

                if (!Grid[r, c].IsMine && !Grid[r, c].IsReward)
                {
                    Grid[r, c].IsMine = true;
                    placedMines++;
                }
            }
        }

        private void PlaceReward()
        {
            bool placed = false;
            while (!placed)
            {
                int r = rand.Next(Rows);
                int c = rand.Next(Columns);

                if (!Grid[r, c].IsMine)
                {
                    Grid[r, c].IsReward = true;
                    placed = true;
                }
            }
        }

        private void CalculateAdjacentMines()
        {
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Columns; c++)
                {
                    if (!Grid[r, c].IsMine)
                    {
                        Grid[r, c].AdjacentMines = CountMinesAround(r, c);
                    }
                }
            }
        }

        private int CountMinesAround(int row, int col)
        {
            int count = 0;
            for (int r = row - 1; r <= row + 1; r++)
            {
                for (int c = col - 1; c <= col + 1; c++)
                {
                    if (r >= 0 && r < Rows && c >= 0 && c < Columns && Grid[r, c].IsMine)
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        public bool RevealCell(int row, int col)
        {
            row--;
            col--;
            if (IsValidCell(row, col) && !Grid[row, col].IsRevealed && !Grid[row, col].IsFlagged)
            {
                Grid[row, col].IsRevealed = true;

                if (Grid[row, col].IsReward)
                {
                    ActivateReward(row + 1, col + 1);
                }

                if (Grid[row, col].IsMine)
                    return true;

                if (Grid[row, col].AdjacentMines == 0)
                {
                    for (int r = row - 1; r <= row + 1; r++)
                    {
                        for (int c = col - 1; c <= col + 1; c++)
                        {
                            if (IsValidCell(r, c))
                            {
                                RevealCell(r + 1, c + 1);
                            }
                        }
                    }
                }
            }
            return false;
        }

        public void ToggleFlag(int row, int col)
        {
            row--;
            col--;
            if (IsValidCell(row, col) && !Grid[row, col].IsRevealed)
            {
                Grid[row, col].IsFlagged = !Grid[row, col].IsFlagged;
            }
        }

        public void ActivateReward(int row, int col)
        {
            row--;
            col--;
            if (IsValidCell(row, col) && Grid[row, col].IsReward && !Grid[row, col].IsRevealed)
            {
                Grid[row, col].IsRevealed = true;
                for (int r = row - 1; r <= row + 1; r++)
                {
                    for (int c = col - 1; c <= col + 1; c++)
                    {
                        if (IsValidCell(r, c) && !Grid[r, c].IsMine)
                        {
                            Grid[r, c].IsRevealed = true;
                        }
                    }
                }
            }
        }

        public string DetermineGameState()
        {
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Columns; c++)
                {
                    if (Grid[r, c].IsMine && Grid[r, c].IsRevealed)
                        return "lost";

                    if (!Grid[r, c].IsMine && !Grid[r, c].IsRevealed)
                        return "ongoing";
                }
            }
            return "won";
        }

        private bool IsValidCell(int row, int col)
        {
            return row >= 0 && row < Rows && col >= 0 && col < Columns;
        }

        public void PrintBoard(bool revealAll = false)
        {
            Console.Write("    ");
            for (int c = 0; c < Columns; c++)
            {
                Console.Write(" " + (c + 1) + "  ");
            }
            Console.WriteLine();

            Console.Write("   ");
            for (int c = 0; c < Columns; c++)
            {
                Console.Write("+---");
            }
            Console.WriteLine("+");

            for (int r = 0; r < Rows; r++)
            {
                Console.Write((r + 1).ToString().PadLeft(2) + " |");
                for (int c = 0; c < Columns; c++)
                {
                    string content;
                    if (revealAll) Grid[r, c].IsRevealed = true;

                    if (!Grid[r, c].IsRevealed)
                        content = Grid[r, c].IsFlagged ? "F" : "#";
                    else if (Grid[r, c].IsMine)
                        content = "*";
                    else if (Grid[r, c].IsReward)
                        content = "$";
                    else
                        content = Grid[r, c].AdjacentMines > 0 ? Grid[r, c].AdjacentMines.ToString() : " ";

                    Console.Write(" " + content + " |");
                }
                Console.WriteLine();

                Console.Write("   ");
                for (int c = 0; c < Columns; c++)
                {
                    Console.Write("+---");
                }
                Console.WriteLine("+");
            }

            Console.WriteLine("\nLegend: # = hidden | F = flag | * = mine | $ = reward\n");
        }
    }
}
