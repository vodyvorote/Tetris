using System.Windows;
using System.Windows.Input;

namespace Tetris
{
    public partial class MainWindow : Window
    {
        private GameViewModel? ViewModel => DataContext as GameViewModel;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (ViewModel == null) return;

            // Чтобы буквы не двигали фигуру, когда мы вводим имя в TextBox
            if (e.OriginalSource is System.Windows.Controls.TextBox) return;

            switch (e.Key)
            {
                case Key.Left:
                    if (ViewModel.MoveLeftCommand.CanExecute(null)) ViewModel.MoveLeftCommand.Execute(null);
                    break;
                case Key.Right:
                    if (ViewModel.MoveRightCommand.CanExecute(null)) ViewModel.MoveRightCommand.Execute(null);
                    break;
                case Key.Up:
                    if (ViewModel.RotateCommand.CanExecute(null)) ViewModel.RotateCommand.Execute(null);
                    break;
                case Key.Down:
                    if (ViewModel.SoftDropCommand.CanExecute(null)) ViewModel.SoftDropCommand.Execute(null);
                    break;
                case Key.Space:
                    if (ViewModel.HardDropCommand.CanExecute(null)) ViewModel.HardDropCommand.Execute(null);
                    break;
                case Key.P:
                    if (ViewModel.TogglePauseCommand.CanExecute(null)) ViewModel.TogglePauseCommand.Execute(null);
                    break;
            }
        }
    }
}