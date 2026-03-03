using System;
using System.Windows;
using System.Windows.Controls;
using TicTacMiniMax;

namespace TicTacToeMiniMax
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            rbComputer.Checked += GameModeChanged;
            rbCoOp.Checked += GameModeChanged;
            rb3x3.Checked += BoardSizeChanged;
            rb6x6.Checked += BoardSizeChanged;

            UpdateDifficultyOptions();
        }

        private void GameModeChanged(object sender, RoutedEventArgs e)
        {
            if (rbComputer.IsChecked == true)
            {
                spComputerMode.Visibility = Visibility.Visible;
                spCoOpMode.Visibility = Visibility.Collapsed;
            }
            else
            {
                spComputerMode.Visibility = Visibility.Collapsed;
                spCoOpMode.Visibility = Visibility.Visible;
            }
        }

        private void BoardSizeChanged(object sender, RoutedEventArgs e)
        {
            UpdateDifficultyOptions();
        }

        private void UpdateDifficultyOptions()
        {
            if (rb3x3.IsChecked == true)
            {
                rbRandom.IsEnabled = true;
                rbEasy.IsEnabled = false;
                rbMedium.IsEnabled = false;
                rbHard.IsEnabled = false;
                rbExpert.IsEnabled = true;

                rbRandom.IsChecked = true;
            }
            else if (rb6x6.IsChecked == true)
            {
                rbRandom.IsEnabled = true;
                rbEasy.IsEnabled = false;
                rbMedium.IsEnabled = true;
                rbHard.IsEnabled = true;
                rbExpert.IsEnabled = false;

                rbRandom.IsChecked = true;
            }
        }

        private void SpielStarten(object sender, RoutedEventArgs e)
        {
            string name1 = txtName1.Text.Trim();
            if (string.IsNullOrEmpty(name1))
            {
                MessageBox.Show("Bitte geben Sie Name1 ein!", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (rbComputer.IsChecked == true)
            {
                ComputerSetup(name1);
            }
            else
            {
                CoUpSetup(name1);
            }
        }

        public void ComputerSetup(string name1)
        {
            int mode = GetSelectedComputerMode();
            int boardSize = rb3x3.IsChecked == true ? 3 : 6;

            GameWindow gameWindow = new GameWindow();
            gameWindow.InitializeComputerGame(mode, name1, boardSize);
            gameWindow.Show();
            this.Close();
        }

        public void CoUpSetup(string name1)
        {
            string name2 = txtName2.Text.Trim();
            if (string.IsNullOrEmpty(name2))
            {
                MessageBox.Show("Bitte geben Sie Name2 ein!", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string[] namen = { name1, name2 };
            int boardSize = rb3x3.IsChecked == true ? 3 : 6;

            GameWindow gameWindow = new GameWindow();
            gameWindow.InitializeCoOpGame(namen, boardSize);
            gameWindow.Show();
            this.Close();
        }

        private int GetSelectedComputerMode()
        {
            if (rbRandom.IsChecked == true) return 1;
            if (rbEasy.IsChecked == true) return 2;
            if (rbMedium.IsChecked == true) return 3;
            if (rbHard.IsChecked == true) return 4;
            if (rbExpert.IsChecked == true) return 5;
            return 1;
        }
    }
}