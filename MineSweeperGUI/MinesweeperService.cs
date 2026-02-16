using System;

namespace MineSweeperGUI

{
    // Handles all game rules and logic
    public class MinesweeperService
    {
        public BoardModel Board { get; private set; }

        private Random rand = new Random();

        public MinesweeperService(int rows, int columns, int mineCount)
        {
            Board = new BoardModel(rows, columns, mineCount);
            InitializeBoard();
            PlaceMines();
            PlaceReward();
            CalculateAdjacentMines();
        }

        private void InitializeBoard()
        {
            for (int r = 0; r < Board.Rows; r++)
            {
                for (int c = 0; c < Board.Columns; c++)
                {
                    Board.Grid[r, c] = new Cell();
                }
            }
        }

        private void PlaceMines()
        {
            int placed = 0;
            while (placed < Board.MineCount)
            {
                int r = rand.Next(Board.Rows);
                int c = rand.Next(Board.Columns);

                if (!Board.Grid[r, c].IsMine && !Board.Grid[r, c].IsReward)
                {
                    Board.Grid[r, c].IsMine = true;
                    placed++;
                }
            }
        }

        private void PlaceReward()
        {
            bool placed = false;
            while (!placed)
            {
                int r = rand.Next(Board.Rows);
                int c = rand.Next(Board.Columns);

                if (!Board.Grid[r, c].IsMine)
                {
                    Board.Grid[r, c].IsReward = true;
                    placed = true;
                }
            }
        }

        private void CalculateAdjacentMines()
        {
            for (int r = 0; r < Board.Rows; r++)
            {
                for (int c = 0; c < Board.Columns; c++)
                {
                    if (!Board.Grid[r, c].IsMine)
                    {
                        Board.Grid[r, c].AdjacentMines = CountMinesAround(r, c);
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
                    if (IsValidCell(r, c) && Board.Grid[r, c].IsMine)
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

            if (!IsValidCell(row, col)) return false;
            if (Board.Grid[row, col].IsRevealed || Board.Grid[row, col].IsFlagged) return false;

            Board.Grid[row, col].IsRevealed = true;

            if (Board.Grid[row, col].IsMine)
                return true;

            if (Board.Grid[row, col].AdjacentMines == 0)
            {
                for (int r = row - 1; r <= row + 1; r++)
                {
                    for (int c = col - 1; c <= col + 1; c++)
                    {
                        RevealCell(r + 1, c + 1);
                    }
                }
            }

            return false;
        }

        public void ToggleFlag(int row, int col)
        {
            row--;
            col--;

            if (IsValidCell(row, col) && !Board.Grid[row, col].IsRevealed)
            {
                Board.Grid[row, col].IsFlagged = !Board.Grid[row, col].IsFlagged;
            }
        }

        public string DetermineGameState()
        {
            for (int r = 0; r < Board.Rows; r++)
            {
                for (int c = 0; c < Board.Columns; c++)
                {
                    if (Board.Grid[r, c].IsMine && Board.Grid[r, c].IsRevealed)
                        return "lost";

                    if (!Board.Grid[r, c].IsMine && !Board.Grid[r, c].IsRevealed)
                        return "ongoing";
                }
            }
            return "won";
        }

        private bool IsValidCell(int row, int col)
        {
            return row >= 0 && row < Board.Rows && col >= 0 && col < Board.Columns;
        }
    }
}
