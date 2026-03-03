using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using TicTacMiniMax;

namespace TicTacToeMiniMax
{
    public partial class GameWindow : Window
    {
        Setup St = new Setup();

        char[,] array;
        char sym1, sym2;
        string[] players;
        int Mode;
        int boardSize;
        bool isComputerMode;
        bool gameStarted = false;
        bool gameEnded = false;

        bool symbolsConfirmed = false;

        bool player1StartsCached = true;


        Button[,] boardButtons;
        bool currentPlayerTurn;

        public GameWindow()
        {
            InitializeComponent();
        }

        public void InitializeComputerGame(int mode, string playerName, int size)
        {
            Mode = mode;
            boardSize = size;
            isComputerMode = true;
            players = new string[] { playerName, "Computer" };

            SpielInfo.Text = $"Computer Mode - {playerName} vs Computer";
            Player1Symbol.Text = $"{playerName} Symbol:";
            Player2Symbol.Text = "Computer Symbol:";
            rbPlayer1First.Content = playerName;
            rbPlayer2First.Content = "Computer";

            BoardHerstellen();
        }

        public void InitializeCoOpGame(string[] namen, int size)
        {
            players = namen;
            boardSize = size;
            isComputerMode = false;

            SpielInfo.Text = $"Co-Op Mode - {namen[0]} vs {namen[1]}";
            Player1Symbol.Text = $"{namen[0]} Symbol:";
            Player2Symbol.Text = $"{namen[1]} Symbol:";
            rbPlayer1First.Content = namen[0];
            rbPlayer2First.Content = namen[1];

            BoardHerstellen();
        }

        private void BoardHerstellen()
        {
            gridGameBoard.Children.Clear();
            gridGameBoard.RowDefinitions.Clear();
            gridGameBoard.ColumnDefinitions.Clear();

            for (int i = 0; i < boardSize; i++)
            {
                gridGameBoard.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
                gridGameBoard.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            }

            boardButtons = new Button[boardSize, boardSize];
            for (int i = 0; i < boardSize; i++)
            {
                for (int j = 0; j < boardSize; j++)
                {
                    Button btn = new Button
                    {
                        FontSize = boardSize == 3 ? 24 : 16,
                        FontWeight = FontWeights.Bold,
                        Background = Brushes.White,
                        BorderBrush = Brushes.Black,
                        BorderThickness = new Thickness(2),
                        Tag = new int[] { i, j }
                    };
                    btn.Click += GridClickButton;

                    Grid.SetRow(btn, i);
                    Grid.SetColumn(btn, j);
                    gridGameBoard.Children.Add(btn);
                    boardButtons[i, j] = btn;
                }
            }
        }

        private void bestätigenSymbole(object sender, RoutedEventArgs e)
        {
            string symbol1 = txtPlayer1Symbol.Text.Trim();
            string symbol2 = txtPlayer2Symbol.Text.Trim();

            if (string.IsNullOrEmpty(symbol1) || string.IsNullOrEmpty(symbol2))
            {
                MessageBox.Show("Bitte geben Sie beide Symbole ein!", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (symbol1 == "*")
            {
                MessageBox.Show("Symbol '*' ist nicht erlaubt für Spieler 1!", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (symbol2 == "*" || symbol2 == symbol1)
            {
                MessageBox.Show("Symbol '*' ist nicht erlaubt oder Symbol bereits verwendet für Spieler 2!", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            sym1 = symbol1[0];
            sym2 = symbol2[0];

            array = new char[boardSize, boardSize];
            for (int i = 0; i < boardSize; i++)
            {
                for (int j = 0; j < boardSize; j++)
                {
                    array[i, j] = '*';
                }
            }

            currentPlayerTurn = rbPlayer1First.IsChecked == true;

            symbolsConfirmed = true;
            player1StartsCached = currentPlayerTurn;

            spSymbolSelection.Visibility = Visibility.Collapsed;
            gridGameBoard.Visibility = Visibility.Visible;

            PlayerSymbols.Text = $"{players[0]}: {sym1} | {players[1]}: {sym2}";
            AktualisierDisplyVonTurn();

            gameStarted = true;
            gameEnded = false;

            if (isComputerMode && !currentPlayerTurn)
            {
                ComputerSpielt();
            }
        }

        private void GridClickButton(object sender, RoutedEventArgs e)
        {
            if (!gameStarted || gameEnded)
                return;

            Button btn = (Button)sender;
            int[] coordinates = (int[])btn.Tag;
            int x = coordinates[0];
            int y = coordinates[1];

            if (array[x, y] != '*')
            {
                Status.Text = "Der Platz ist nicht frei! Bitte versuchen Sie eine andere Position";
                return;
            }

            char currentSymbol = currentPlayerTurn ? sym1 : sym2;
            array[x, y] = currentSymbol;
            btn.Content = currentSymbol.ToString();
            btn.Background = currentPlayerTurn ? Brushes.LightBlue : Brushes.LightCoral;

            Status.Text = "";

            bool continueGame = CheckGameEnd();
            if (!continueGame)
            {
                gameEnded = true;
                return;
            }

            currentPlayerTurn = !currentPlayerTurn;
            AktualisierDisplyVonTurn();

            if (isComputerMode && !currentPlayerTurn)
            {
                ComputerSpielt();
            }
        }

        private void ComputerSpielt()
        {
            if (gameEnded) return;

            int x, y;

            if (Mode == 1)
            {
                do
                {
                    Random rn = new Random();
                    x = rn.Next(0, boardSize);
                    y = rn.Next(0, boardSize);
                } while (array[x, y] != '*');
            }
            else
            {
                int depthLimit = GetDepthLimit();
                (x, y) = St.GetBestMove(array, depthLimit, sym2, sym1);
            }

            array[x, y] = sym2;
            boardButtons[x, y].Content = sym2.ToString();
            boardButtons[x, y].Background = Brushes.LightCoral;

            bool continueGame = CheckGameEnd();
            if (!continueGame)
            {
                gameEnded = true;
                return;
            }

            currentPlayerTurn = true;
            AktualisierDisplyVonTurn();
        }

        private int GetDepthLimit()
        {
            switch (Mode)
            {
                case 2: return 1;  // Easy
                case 3: return 3;  // Medium
                case 4: return 4;  // Hard
                case 5: return 6;  // Expert
                default: return 2;
            }
        }

        private void AktualisierDisplyVonTurn()
        {
            if (gameEnded) return;

            string currentPlayer = currentPlayerTurn ? players[0] : players[1];
            char currentSymbol = currentPlayerTurn ? sym1 : sym2;
            Current.Text = $"Aktueller Zug: {currentPlayer} ({currentSymbol})";
        }

        private bool CheckGameEnd()
        {
            bool Continue;
            int winner;

            if (boardSize == 6)
            {
                Continue = St.Bewertung6x6WPF(array, sym1, sym2, players, out winner);
            }
            else
            {
                Continue = St.Bewertung3x3WPF(array, sym1, sym2, players, out winner);
            }

            if (!Continue)
            {
                if (winner == 1)
                {
                    Current.Text = "";
                    Status.Text = $" {players[0]} hat gewonnen! ";
                    Status.Foreground = Brushes.Green;
                }
                else if (winner == 2)
                {
                    Current.Text = "";
                    Status.Text = $" {players[1]} hat gewonnen! ";
                    Status.Foreground = Brushes.Green;
                }
                else
                {
                    Current.Text = "";
                    Status.Text = "DRAW!!";
                    Status.Foreground = Brushes.Orange;
                }
            }

            return Continue;
        }
        private void neuSpiel(object sender, RoutedEventArgs e)
        {
            if (array == null || array.GetLength(0) != boardSize)
                array = new char[boardSize, boardSize];

            for (int i = 0; i < boardSize; i++)
                for (int j = 0; j < boardSize; j++)
                {
                    array[i, j] = '*';
                    boardButtons[i, j].Content = "";
                    boardButtons[i, j].Background = Brushes.White;
                }

            Status.Text = "";
            Status.Foreground = Brushes.DarkRed;
            Current.Text = "";

            gameEnded = false;
            gameStarted = false;

            if (symbolsConfirmed)
            {
                gridGameBoard.Visibility = Visibility.Visible;
                spSymbolSelection.Visibility = Visibility.Collapsed;

                currentPlayerTurn = player1StartsCached;
                PlayerSymbols.Text = $"{players[0]}: {sym1} | {players[1]}: {sym2}";
                AktualisierDisplyVonTurn();

                gameStarted = true;

                if (isComputerMode && !currentPlayerTurn)
                    Dispatcher.BeginInvoke(new Action(() => ComputerSpielt()),
                        System.Windows.Threading.DispatcherPriority.Background);
            }
            else
            {
                gridGameBoard.Visibility = Visibility.Collapsed;
                spSymbolSelection.Visibility = Visibility.Visible;
            }
        }

        private void menu(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}