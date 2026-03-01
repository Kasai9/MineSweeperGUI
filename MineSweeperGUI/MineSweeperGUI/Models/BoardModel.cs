namespace MineSweeperGUI

{
    // Holds board data only
    public class BoardModel
    {
        public int Rows { get; }
        public int Columns { get; }
        public int MineCount { get; }
        public Cell[,] Grid { get; }

        public BoardModel(int rows, int columns, int mineCount)
        {
            Rows = rows;
            Columns = columns;
            MineCount = mineCount;
            Grid = new Cell[rows, columns];
        }
    }
}
