namespace Tetris
{
    public class GameGrid
    {
        public Block[,] Grid { get; private set; }
        public int Rows { get; }
        public int Columns { get; }

        public GameGrid(int rows, int columns)
        {
            Rows = rows;
            Columns = columns;
            Grid = new Block[Rows, Columns];
        }

        public bool IsInside(int r, int c) => r >= 0 && r < Rows && c >= 0 && c < Columns;
        public bool IsEmpty(int r, int c) => Grid[r, c] == null;

        public bool IsValidMove(Tetromino tetromino, int currentRow, int currentCol)
        {
            for (int r = 0; r < tetromino.Rows; r++)
            {
                for (int c = 0; c < tetromino.Columns; c++)
                {
                    if (tetromino.GetBlock(r, c) != null)
                    {
                        int gridR = currentRow + r;
                        int gridC = currentCol + c;

                        // Буферная зона сверху (чтобы I-фигура спавнилась ровно)
                        if (gridR >= 0 && !IsInside(gridR, gridC)) return false;
                        if (gridR >= 0 && !IsEmpty(gridR, gridC)) return false;
                    }
                }
            }
            return true;
        }

        public void PlaceTetromino(Tetromino tetromino, int currentRow, int currentCol)
        {
            for (int r = 0; r < tetromino.Rows; r++)
            {
                for (int c = 0; c < tetromino.Columns; c++)
                {
                    if (tetromino.GetBlock(r, c) != null)
                    {
                        int gridR = currentRow + r;
                        int gridC = currentCol + c;
                        if (gridR >= 0 && gridR < Rows && gridC >= 0 && gridC < Columns)
                        {
                            Grid[gridR, gridC] = new Block { Color = tetromino.Color, IsActive = false };
                        }
                    }
                }
            }
        }

        private bool IsRowFull(int r)
        {
            for (int c = 0; c < Columns; c++)
                if (Grid[r, c] == null) return false;
            return true;
        }

        private void ClearRow(int r)
        {
            for (int c = 0; c < Columns; c++) Grid[r, c] = null;
        }

        private void MoveRowDown(int r, int numRows)
        {
            for (int c = 0; c < Columns; c++)
            {
                Grid[r + numRows, c] = Grid[r, c];
                Grid[r, c] = null;
            }
        }

        public int ClearFullRows()
        {
            int clearedRows = 0;
            for (int r = Rows - 1; r >= 0; r--)
            {
                if (IsRowFull(r))
                {
                    ClearRow(r);
                    clearedRows++;
                }
                else if (clearedRows > 0)
                {
                    MoveRowDown(r, clearedRows);
                }
            }
            return clearedRows;
        }

        public bool IsGameOver(Tetromino currentTetromino)
        {
            int startRow = 0;
            int startCol = (Columns - currentTetromino.Columns) / 2;
            return !IsValidMove(currentTetromino, startRow, startCol);
        }
    }
}