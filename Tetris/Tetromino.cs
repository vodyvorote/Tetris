using System.Windows.Media;

namespace Tetris
{
    public abstract class Tetromino
    {
        protected Block[,] shape;
        public Color Color { get; protected set; }
        public int Rows => shape.GetLength(0);
        public int Columns => shape.GetLength(1);

        public Block GetBlock(int r, int c) => shape[r, c];

        public void Rotate()
        {
            Block[,] newShape = new Block[Columns, Rows];
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Columns; c++)
                {
                    newShape[c, Rows - 1 - r] = shape[r, c];
                }
            }
            shape = newShape;
        }
    }

    public class I_Tetromino : Tetromino
    {
        public I_Tetromino()
        {
            Color = Colors.Cyan;
            shape = new Block[,]
            {
                { null, null, null, null },
                { new Block { Color = Color, IsActive = true }, new Block { Color = Color, IsActive = true }, new Block { Color = Color, IsActive = true }, new Block { Color = Color, IsActive = true } },
                { null, null, null, null },
                { null, null, null, null }
            };
        }
    }

    public class O_Tetromino : Tetromino
    {
        public O_Tetromino()
        {
            Color = Colors.Yellow;
            shape = new Block[,]
            {
                { new Block { Color = Color, IsActive = true }, new Block { Color = Color, IsActive = true } },
                { new Block { Color = Color, IsActive = true }, new Block { Color = Color, IsActive = true } }
            };
        }
        public new void Rotate() { }
    }

    public class T_Tetromino : Tetromino
    {
        public T_Tetromino()
        {
            Color = Colors.Purple;
            shape = new Block[,]
            {
                { null, new Block { Color = Color, IsActive = true }, null },
                { new Block { Color = Color, IsActive = true }, new Block { Color = Color, IsActive = true }, new Block { Color = Color, IsActive = true } },
                { null, null, null }
            };
        }
    }

    public class S_Tetromino : Tetromino
    {
        public S_Tetromino()
        {
            Color = Colors.Green;
            shape = new Block[,]
            {
                { null, new Block { Color = Color, IsActive = true }, new Block { Color = Color, IsActive = true } },
                { new Block { Color = Color, IsActive = true }, new Block { Color = Color, IsActive = true }, null },
                { null, null, null }
            };
        }
    }

    public class Z_Tetromino : Tetromino
    {
        public Z_Tetromino()
        {
            Color = Colors.Red;
            shape = new Block[,]
            {
                { new Block { Color = Color, IsActive = true }, new Block { Color = Color, IsActive = true }, null },
                { null, new Block { Color = Color, IsActive = true }, new Block { Color = Color, IsActive = true } },
                { null, null, null }
            };
        }
    }

    public class J_Tetromino : Tetromino
    {
        public J_Tetromino()
        {
            Color = Colors.Blue;
            shape = new Block[,]
            {
                { new Block { Color = Color, IsActive = true }, null, null },
                { new Block { Color = Color, IsActive = true }, new Block { Color = Color, IsActive = true }, new Block { Color = Color, IsActive = true } },
                { null, null, null }
            };
        }
    }

    public class L_Tetromino : Tetromino
    {
        public L_Tetromino()
        {
            Color = Colors.Orange;
            shape = new Block[,]
            {
                { null, null, new Block { Color = Color, IsActive = true } },
                { new Block { Color = Color, IsActive = true }, new Block { Color = Color, IsActive = true }, new Block { Color = Color, IsActive = true } },
                { null, null, null }
            };
        }
    }
}