namespace Pynashki
{
    public partial class Pyatnshki : Form
    {
        
       string[,] GameField = {
       {"1", "2", "3", "4"},
       {"5", "6", "7", "8"},
       {"9", "10", "11", "12"},
       {"13", "14", "15", ""}
       };
        int EmptyCell = 15;
        public Pyatnshki()
        {
            InitializeComponent();
        }

        private void dataGridViewPyatnshki_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            int row = e.RowIndex;
            int col = e.ColumnIndex;

            // Позиция пустой ячейки
            int emptyRow = EmptyCell / 4; // по строке
            int emptyCol = EmptyCell % 4; // по столбцу

            // Проверка соседности (разница по одной оси = 1, по другой = 0)
            int dr = Math.Abs(row - emptyRow);
            int dc = Math.Abs(col - emptyCol);

            if ((dr + dc) != 1) return; // не соседняя — игнорируем

          
            string temp = GameField[row, col];
            GameField[row, col] = GameField[emptyRow, emptyCol];
            GameField[emptyRow, emptyCol] = temp;

            
            dataGridViewPyatnshki.Rows[row].Cells[col].Value = GameField[row, col];
            dataGridViewPyatnshki.Rows[emptyRow].Cells[emptyCol].Value = GameField[emptyRow, emptyCol];

            // Обновляем индекс пустой ячейки
            EmptyCell = row * 4 + col;
            if (CheckWin())
            {
                MessageBox.Show("Поздравляем! Ты собрал пятнашки!");
            }
        }
        private bool CheckWin()
        {
            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    // Последняя клетка должна быть пустой
                    if (row == 3 && col == 3)
                    {
                        if (GameField[row, col] != "")
                            return false;
                    }
                    else
                    {
                        int expected = row * 4 + col + 1;

                        if (GameField[row, col] != expected.ToString())
                            return false;
                    }
                }
            }

            return true;
        }
        private bool IsSolvable(string[] tiles)
        {
            int inversions = 0;

            for (int i = 0; i < 16; i++)
            {
                if (tiles[i] == "") continue;

                for (int j = i + 1; j < 16; j++)
                {
                    if (tiles[j] == "") continue;

                    if (int.Parse(tiles[i]) > int.Parse(tiles[j]))
                    {
                        inversions++;
                    }
                }
            }

            int emptyRowFromBottom = 4 - Array.IndexOf(tiles, "") / 4;

            return (inversions + emptyRowFromBottom) % 2 == 1;
        }
        private void Pyatnshki_Load(object sender, EventArgs e)
        {
            string[] tiles = {
           "1", "2", "3", "4",
           "5", "6", "7", "8",
           "9", "10", "11", "12",
           "13", "15", "14", ""
           };
            Random random = new Random();
            for (int i = 0; i<1000; i++)
            {
                int a = random.Next(16);
                int b = random.Next(16);
                string temp1 = tiles[a];
                tiles[a] = tiles[b];
                tiles[b] = temp1;
            }
            for (int i = 0; i < 16; i++)
            {
                int newwrow = i / 4;
                int newcol = i % 4;
                GameField[newwrow, newcol] = tiles[i];
                if (tiles[i] == "")
                {
                    EmptyCell = i;
                }
            }
            while (!IsSolvable(tiles))
            {
                for (int i = 0; i < 1000; i++)
                {
                    int a = random.Next(16);
                    int b = random.Next(16);

                    string temp1 = tiles[a];
                    tiles[a] = tiles[b];
                    tiles[b] = temp1;
                }
            }
            for (int row = 0; row < 4; row++)
            {
                dataGridViewPyatnshki.Rows.Add(GameField[row, 0], GameField[row, 1], GameField[row, 2], GameField[row,3]);

            }
            dataGridViewPyatnshki.AllowUserToAddRows = false;
        }
    }
}
