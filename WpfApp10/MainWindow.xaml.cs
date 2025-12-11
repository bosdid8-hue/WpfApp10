using System.Windows;
using System.Windows.Controls;

namespace WpfApp10
{
    public partial class MainWindow : Window
    {
        private bool isXTurn = true;
        private bool gameEnded = false;

        public MainWindow()
        {
            InitializeComponent();
            ResetGame();
        }

        private void CellButton_Click(object sender, RoutedEventArgs e)
        {
            if (gameEnded) return;

            var button = sender as Button;
            if (button == null || !string.IsNullOrEmpty(button.Content?.ToString())) return;

            button.Content = isXTurn ? "X" : "O";
            button.Foreground = isXTurn ? System.Windows.Media.Brushes.DarkBlue : System.Windows.Media.Brushes.DarkRed;

            if (CheckWin())
            {
                gameEnded = true;
                string winner = isXTurn ? "X" : "O";
                MessageBox.Show($"{winner} победил!", "Победа!", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (IsBoardFull())
            {
                gameEnded = true;
                MessageBox.Show("Ничья!", "Игра окончена", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            isXTurn = !isXTurn;
        }

        private bool CheckWin()
        {
            string[,] board = new string[3, 3];
            var cells = new[] { cell1, cell2, cell3, cell4, cell5, cell6, cell7, cell8, cell9 };
            for (int i = 0; i < 9; i++)
                board[i / 3, i % 3] = (cells[i].Content as string) ?? "";

            string p = isXTurn ? "X" : "O";

            // Строки
            for (int r = 0; r < 3; r++)
                if (board[r, 0] == p && board[r, 1] == p && board[r, 2] == p) return true;

            // Столбцы
            for (int c = 0; c < 3; c++)
                if (board[0, c] == p && board[1, c] == p && board[2, c] == p) return true;

            // Диагонали
            if (board[0, 0] == p && board[1, 1] == p && board[2, 2] == p) return true;
            if (board[0, 2] == p && board[1, 1] == p && board[2, 0] == p) return true;

            return false;
        }

        private bool IsBoardFull()
        {
            foreach (var cell in new[] { cell1, cell2, cell3, cell4, cell5, cell6, cell7, cell8, cell9 })
                if (string.IsNullOrEmpty(cell.Content?.ToString())) return false;
            return true;
        }

        private void ResetGame()
        {
            foreach (var cell in new[] { cell1, cell2, cell3, cell4, cell5, cell6, cell7, cell8, cell9 })
            {
                cell.Content = "";
                cell.Foreground = System.Windows.Media.Brushes.Black;
            }

            isXTurn = true;
            gameEnded = false;
        }

        private void ResetGameButton_Click(object sender, RoutedEventArgs e)
        {
            ResetGame();
        }
    }
}