using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace Tetris
{
    public class GameViewModel : INotifyPropertyChanged
    {
        private const int GameRows = 20;
        private const int GameColumns = 10;
        private const int InitialDropDelay = 500;

        private GameGrid _gameGrid = null!;
        private Tetromino _currentTetromino = null!;
        private Tetromino _nextTetromino = null!;
        private DispatcherTimer _gameTimer = null!;
        private Random _random = new Random();

        private int _score;
        private int _level;
        private int _linesCleared;
        private bool _isGameOver;
        private bool _isPaused;
        private bool _isMainMenu = true;
        private bool _isRecordSaved;
        private string _playerName = string.Empty;

        private int _tetrominoRow;
        private int _tetrominoCol;

        private readonly IRecordManager _recordManager = new JsonRecordManager();

        public ObservableCollection<ObservableCollection<Block?>> GameBoard { get; set; } = null!;
        public ObservableCollection<ObservableCollection<Block?>> NextTetrominoPreview { get; set; } = null!;

        public int Score { get => _score; set { _score = value; OnPropertyChanged(); } }
        public int Level { get => _level; set { _level = value; OnPropertyChanged(); UpdateDropSpeed(); } }
        public int LinesCleared { get => _linesCleared; set { _linesCleared = value; OnPropertyChanged(); Level = 1 + (LinesCleared / 10); } }
        public bool IsGameOver { get => _isGameOver; set { _isGameOver = value; OnPropertyChanged(); if (_isGameOver) _gameTimer.Stop(); } }
        public bool IsPaused { get => _isPaused; set { _isPaused = value; OnPropertyChanged(); if (_isPaused) _gameTimer.Stop(); else if (!IsGameOver && !IsMainMenu) _gameTimer.Start(); } }
        public bool IsMainMenu { get => _isMainMenu; set { _isMainMenu = value; OnPropertyChanged(); if (_isMainMenu && _gameTimer != null) _gameTimer.Stop(); } }
        public string PlayerName { get => _playerName; set { _playerName = value; OnPropertyChanged(); } }

        public ICommand StartNewGameCommand { get; private set; } = null!;
        public ICommand MoveLeftCommand { get; private set; } = null!;
        public ICommand MoveRightCommand { get; private set; } = null!;
        public ICommand RotateCommand { get; private set; } = null!;
        public ICommand SoftDropCommand { get; private set; } = null!;
        public ICommand HardDropCommand { get; private set; } = null!;
        public ICommand TogglePauseCommand { get; private set; } = null!;
        public ICommand SaveRecordCommand { get; private set; } = null!;
        public ICommand ReturnToMenuCommand { get; private set; } = null!;
        public ICommand ExitGameCommand { get; private set; } = null!;

        public GameViewModel()
        {
            InitializeCommands();
            InitializeGameBoard();
            InitializeNextTetrominoPreview();
            InitializeGameTimer();
            IsMainMenu = true;
        }

        private void InitializeCommands()
        {
            StartNewGameCommand = new RelayCommand(_ => StartNewGame(), _ => IsGameOver || IsPaused || IsMainMenu);
            MoveLeftCommand = new RelayCommand(_ => MoveTetromino(-1), _ => !IsGameOver && !IsPaused && !IsMainMenu);
            MoveRightCommand = new RelayCommand(_ => MoveTetromino(1), _ => !IsGameOver && !IsPaused && !IsMainMenu);
            RotateCommand = new RelayCommand(_ => RotateTetromino(), _ => !IsGameOver && !IsPaused && !IsMainMenu);
            SoftDropCommand = new RelayCommand(_ => DropTetromino(false), _ => !IsGameOver && !IsPaused && !IsMainMenu);
            HardDropCommand = new RelayCommand(_ => DropTetromino(true), _ => !IsGameOver && !IsPaused && !IsMainMenu);
            TogglePauseCommand = new RelayCommand(_ => IsPaused = !IsPaused, _ => !IsGameOver && !IsMainMenu);
            SaveRecordCommand = new RelayCommand(_ => SaveRecord(), _ => IsGameOver && !_isRecordSaved && !string.IsNullOrWhiteSpace(PlayerName));
            ReturnToMenuCommand = new RelayCommand(_ => ReturnToMenu());
            ExitGameCommand = new RelayCommand(_ => Application.Current.Shutdown());
        }

        private void InitializeGameBoard()
        {
            GameBoard = new ObservableCollection<ObservableCollection<Block?>>();
            for (int r = 0; r < GameRows; r++)
            {
                var row = new ObservableCollection<Block?>();
                for (int c = 0; c < GameColumns; c++) row.Add(null);
                GameBoard.Add(row);
            }
        }

        private void InitializeNextTetrominoPreview()
        {
            NextTetrominoPreview = new ObservableCollection<ObservableCollection<Block?>>();
            for (int r = 0; r < 4; r++)
            {
                var row = new ObservableCollection<Block?>();
                for (int c = 0; c < 4; c++) row.Add(null);
                NextTetrominoPreview.Add(row);
            }
        }

        private void InitializeGameTimer()
        {
            _gameTimer = new DispatcherTimer();
            _gameTimer.Tick += GameLoop;
            _gameTimer.Interval = TimeSpan.FromMilliseconds(InitialDropDelay);
        }

        private void GameLoop(object? sender, EventArgs e) => DropTetromino(false);

        private void UpdateDropSpeed()
        {
            if (_gameTimer == null) return;
            double newDelay = InitialDropDelay * Math.Pow(0.9, Level - 1);
            _gameTimer.Interval = TimeSpan.FromMilliseconds(Math.Max(50, newDelay));
        }

        private void StartNewGame()
        {
            _gameGrid = new GameGrid(GameRows, GameColumns);
            Score = 0;
            Level = 1;
            LinesCleared = 0;
            IsGameOver = false;
            IsPaused = false;
            IsMainMenu = false;
            _isRecordSaved = false;
            PlayerName = string.Empty;

            ClearGameBoardView();
            ClearNextTetrominoPreview();
            _nextTetromino = GenerateRandomTetromino();
            SpawnNewTetromino();
            _gameTimer.Start();
        }

        private void ReturnToMenu()
        {
            _gameTimer.Stop();
            IsPaused = false;
            IsGameOver = false;
            IsMainMenu = true;
        }

        private void ClearGameBoardView()
        {
            for (int r = 0; r < GameRows; r++)
                for (int c = 0; c < GameColumns; c++)
                    GameBoard[r][c] = null;
        }

        private void ClearNextTetrominoPreview()
        {
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                    NextTetrominoPreview[r][c] = null;
        }

        private Tetromino GenerateRandomTetromino()
        {
            return _random.Next(7) switch
            {
                0 => new I_Tetromino(),
                1 => new J_Tetromino(),
                2 => new L_Tetromino(),
                3 => new O_Tetromino(),
                4 => new S_Tetromino(),
                5 => new T_Tetromino(),
                6 => new Z_Tetromino(),
                _ => new I_Tetromino()
            };
        }

        private void SpawnNewTetromino()
        {
            _currentTetromino = _nextTetromino;
            _nextTetromino = GenerateRandomTetromino();

            _tetrominoRow = 0;
            _tetrominoCol = (GameColumns - _currentTetromino.Columns) / 2;

            if (_gameGrid.IsGameOver(_currentTetromino))
            {
                RedrawBoard();
                IsGameOver = true;
            }
            else
            {
                RedrawBoard();
                DrawNextTetrominoPreview();
            }
        }

        private void MoveTetromino(int colOffset)
        {
            if (_gameGrid.IsValidMove(_currentTetromino, _tetrominoRow, _tetrominoCol + colOffset))
            {
                _tetrominoCol += colOffset;
                RedrawBoard();
            }
        }

        private void RotateTetromino()
        {
            if (_currentTetromino is O_Tetromino) return;

            _currentTetromino.Rotate();
            if (!_gameGrid.IsValidMove(_currentTetromino, _tetrominoRow, _tetrominoCol))
            {
                _currentTetromino.Rotate();
                _currentTetromino.Rotate();
                _currentTetromino.Rotate();
            }
            else
            {
                RedrawBoard();
            }
        }

        private void DropTetromino(bool hardDrop)
        {
            if (hardDrop)
            {
                while (_gameGrid.IsValidMove(_currentTetromino, _tetrominoRow + 1, _tetrominoCol))
                {
                    _tetrominoRow++;
                    Score += 2;
                }
                LockTetromino();
            }
            else
            {
                if (_gameGrid.IsValidMove(_currentTetromino, _tetrominoRow + 1, _tetrominoCol))
                {
                    _tetrominoRow++;
                    RedrawBoard();
                }
                else
                {
                    LockTetromino();
                }
            }
        }

        private void LockTetromino()
        {
            _gameGrid.PlaceTetromino(_currentTetromino, _tetrominoRow, _tetrominoCol);

            int cleared = _gameGrid.ClearFullRows();
            if (cleared > 0)
            {
                LinesCleared += cleared;
                Score += cleared switch
                {
                    1 => 100 * Level,
                    2 => 300 * Level,
                    3 => 500 * Level,
                    4 => 800 * Level,
                    _ => 0
                };
            }

            SpawnNewTetromino();
        }
        private void RedrawBoard()
        {
            for (int r = 0; r < GameRows; r++)
            {
                for (int c = 0; c < GameColumns; c++)
                {
                    GameBoard[r][c] = _gameGrid.Grid[r, c];
                }
            }
            for (int r = 0; r < _currentTetromino.Rows; r++)
            {
                for (int c = 0; c < _currentTetromino.Columns; c++)
                {
                    if (_currentTetromino.GetBlock(r, c) != null)
                    {
                        int gridR = _tetrominoRow + r;
                        int gridC = _tetrominoCol + c;
                        if (gridR >= 0 && gridR < GameRows && gridC >= 0 && gridC < GameColumns)
                        {
                            GameBoard[gridR][gridC] = new Block { Color = _currentTetromino.Color, IsActive = true };
                        }
                    }
                }
            }
        }
        private void DrawNextTetrominoPreview()
        {
            ClearNextTetrominoPreview();
            for (int r = 0; r < _nextTetromino.Rows; r++)
            {
                for (int c = 0; c < _nextTetromino.Columns; c++)
                {
                    if (_nextTetromino.GetBlock(r, c) != null)
                    {
                        NextTetrominoPreview[r][c] = new Block { Color = _nextTetromino.Color, IsActive = true };
                    }
                }
            }
        }
        private void SaveRecord()
        {
            _recordManager.AddRecord(new Record
            {
                PlayerName = PlayerName.Trim(),
                Score = Score,
                Date = DateTime.Now
            });
            _isRecordSaved = true;
            CommandManager.InvalidateRequerySuggested();
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}