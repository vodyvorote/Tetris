using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace Tetris
{
    public class Block : INotifyPropertyChanged
    {
        private Color _color;
        private bool _isActive;

        public Color Color
        {
            get => _color;
            set { _color = value; OnPropertyChanged(); }
        }

        public bool IsActive
        {
            get => _isActive;
            set { _isActive = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}