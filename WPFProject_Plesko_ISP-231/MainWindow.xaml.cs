using System.Security.Cryptography.Pkcs;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Media;

namespace WPFProject_Plesko_ISP_231
{
    public partial class MainWindow : Window
    {
        List<bool> SpacesList = new List<bool> { false, false, false, false, false, false, false, false, false };
        List<string> SpacesListChars = new List<string> { "0", "0", "0", "0", "0", "0", "0", "0", "0" };

        public MainWindow()
        {
            InitializeComponent();
        }
        private void TakePlace()
        {
            Turn.Text = "Ход Компьютера";
            Turn.Foreground = Brushes.Red;
            bool TakenPlace = false;

            while (TakenPlace != true)
            {
                if (((SpacesListChars[1] == "X" && SpacesListChars[2] == "X") || (SpacesListChars[3] == "X" && SpacesListChars[6] == "X")) || ((SpacesListChars[1] == "O" && SpacesListChars[2] == "O") || (SpacesListChars[3] == "O" && SpacesListChars[6] == "O")) || ((SpacesListChars[4] == "O" && SpacesListChars[8] == "O") || (SpacesListChars[8] == "O" && SpacesListChars[4] == "O")))
                {
                    P1.Content = "O";
                    SpacesListChars[0] = "O";
                    SpacesList[0] = true;
                    TakenPlace = true;
                }
                else if (((SpacesListChars[0] == "X" && SpacesListChars[2] == "X") || (SpacesListChars[4] == "X" && SpacesListChars[7] == "X")) || ((SpacesListChars[0] == "O" && SpacesListChars[2] == "O") || (SpacesListChars[4] == "O" && SpacesListChars[7] == "O")))
                {
                    P2.Content = "O";
                    SpacesListChars[1] = "O";
                    SpacesList[1] = true;
                    TakenPlace = true;
                }
                else if (((SpacesListChars[1] == "X" && SpacesListChars[0] == "X") || (SpacesListChars[5] == "X" && SpacesListChars[8] == "X")) || ((SpacesListChars[1] == "O" && SpacesListChars[0] == "O") || (SpacesListChars[5] == "O" && SpacesListChars[8] == "O")) || ((SpacesListChars[4] == "O" && SpacesListChars[6] == "O") || (SpacesListChars[4] == "O" && SpacesListChars[6] == "O")))
                {
                    P3.Content = "O";
                    SpacesListChars[2] = "O";
                    SpacesList[2] = true;
                    TakenPlace = true;
                }
                else if (((SpacesListChars[0] == "X" && SpacesListChars[6] == "X") || (SpacesListChars[4] == "X" && SpacesListChars[5] == "X")) || ((SpacesListChars[0] == "O" && SpacesListChars[6] == "O") || (SpacesListChars[4] == "O" && SpacesListChars[5] == "O")))
                {
                    P4.Content = "O";
                    SpacesListChars[3] = "O";
                    SpacesList[3] = true;
                    TakenPlace = true;
                }
                else if (((SpacesListChars[0] == "X" && SpacesListChars[8] == "X") || (SpacesListChars[6] == "X" && SpacesListChars[2] == "X")) || ((SpacesListChars[0] == "O" && SpacesListChars[8] == "O") || (SpacesListChars[6] == "O" && SpacesListChars[2] == "O")) || ((SpacesListChars[3] == "X" && SpacesListChars[5] == "X") || (SpacesListChars[1] == "X" && SpacesListChars[7] == "X")) || ((SpacesListChars[3] == "O" && SpacesListChars[5] == "O") || (SpacesListChars[1] == "O" && SpacesListChars[7] == "O")))
                {
                    P5.Content = "O";
                    SpacesListChars[4] = "O";
                    SpacesList[4] = true;
                    TakenPlace = true;
                }
                else if (((SpacesListChars[2] == "X" && SpacesListChars[8] == "X") || (SpacesListChars[3] == "X" && SpacesListChars[4] == "X")) || ((SpacesListChars[2] == "O" && SpacesListChars[8] == "O") || (SpacesListChars[3] == "O" && SpacesListChars[4] == "O")))
                {
                    P6.Content = "O";
                    SpacesListChars[5] = "O";
                    SpacesList[5] = true;
                    TakenPlace = true;
                }
                else if (((SpacesListChars[0] == "X" && SpacesListChars[3] == "X") || (SpacesListChars[7] == "X" && SpacesListChars[8] == "X")) || ((SpacesListChars[0] == "O" && SpacesListChars[3] == "O") || (SpacesListChars[7] == "O" && SpacesListChars[8] == "O")) || ((SpacesListChars[4] == "X" && SpacesListChars[2] == "X") || (SpacesListChars[4] == "O" && SpacesListChars[2] == "O")))
                {
                    P7.Content = "O";
                    SpacesListChars[6] = "O";
                    SpacesList[6] = true;
                    TakenPlace = true;
                }
                else if (((SpacesListChars[1] == "X" && SpacesListChars[4] == "X") || (SpacesListChars[6] == "X" && SpacesListChars[8] == "X")) || ((SpacesListChars[1] == "O" && SpacesListChars[4] == "O") || (SpacesListChars[6] == "O" && SpacesListChars[8] == "O")))
                {
                    P8.Content = "O";
                    SpacesListChars[7] = "O";
                    SpacesList[7] = true;
                    TakenPlace = true;
                }
                else if (((SpacesListChars[2] == "X" && SpacesListChars[5] == "X") || (SpacesListChars[6] == "X" && SpacesListChars[7] == "X")) || ((SpacesListChars[2] == "O" && SpacesListChars[5] == "O") || (SpacesListChars[7] == "O" && SpacesListChars[6] == "O")) || ((SpacesListChars[0] == "X" && SpacesListChars[4] == "X") || (SpacesListChars[4] == "O" && SpacesListChars[0] == "O")))
                {
                    P9.Content = "O";
                    SpacesListChars[8] = "O";
                    SpacesList[8] = true;
                    TakenPlace = true;
                }

                else if ((SpacesListChars[0] == "X" && SpacesListChars[3] == "X" && SpacesListChars[6] == "X") || (SpacesListChars[1] == "X" && SpacesListChars[4] == "X" && SpacesListChars[7] == "X") || (SpacesListChars[2] == "X" && SpacesListChars[5] == "X" && SpacesListChars[8] == "X") || (SpacesListChars[0] == "X" && SpacesListChars[4] == "X" && SpacesListChars[8] == "X") || (SpacesListChars[6] == "X" && SpacesListChars[4] == "X" && SpacesListChars[2] == "X"))
                {
                    Game.Text = "Вы победили!";
                    MessageBox.Show("Поздравляю с победой! Проект был выполнен Плеско Данилом, ИСП-231", "Победа!", MessageBoxButton.OK, MessageBoxImage.Information);
                    TakenPlace = true;
                }
                else if ((SpacesListChars[0] == "O" && SpacesListChars[3] == "O" && SpacesListChars[6] == "O") || (SpacesListChars[1] == "O" && SpacesListChars[4] == "O" && SpacesListChars[7] == "O") || (SpacesListChars[2] == "O" && SpacesListChars[5] == "O" && SpacesListChars[8] == "O") || (SpacesListChars[0] == "O" && SpacesListChars[4] == "O" && SpacesListChars[8] == "O") || (SpacesListChars[6] == "O" && SpacesListChars[4] == "O" && SpacesListChars[2] == "O"))
                {
                    Game.Text = "Вы проиграли!";
                    MessageBox.Show("Удачи в следующий раз! Проект был выполнен Плеско Данилом, ИСП-231", "Поражение!", MessageBoxButton.OK, MessageBoxImage.Information);
                    TakenPlace = true;
                }
                else if (SpacesList.Contains(false)!=true)
                {
                    MessageBox.Show("Ничья. Проект был выполнен Плеско Данилом, ИСП-231","Ничья",MessageBoxButton.OK,MessageBoxImage.Information);
                }
                else
                {
                    Random random = new Random();
                    bool pickedfree = false;
                    while (!pickedfree || SpacesList.Contains(false) != true)
                    {
                        int randomNumber = random.Next(0, 9);
                        if (SpacesListChars[randomNumber] == "0") {
                            switch (randomNumber)
                            {
                                case 0:
                                    SpacesList[0] = true;
                                    P1.Content = "O";
                                    SpacesListChars[0] = "O";
                                    break;
                                case 1:
                                    SpacesList[1] = true;
                                    P2.Content = "O";
                                    SpacesListChars[1] = "O";
                                    break;
                                case 2:
                                    SpacesList[2] = true;
                                    P3.Content = "O";
                                    SpacesListChars[2] = "O";
                                    break;
                                case 3:
                                    SpacesList[3] = true;
                                    P4.Content = "O";
                                    SpacesListChars[3] = "O";
                                    break;
                                case 4:
                                    SpacesList[4] = true;
                                    P5.Content = "O";
                                    SpacesListChars[4] = "O";
                                    break;
                                case 5:
                                    SpacesList[5] = true;
                                    P6.Content = "O";
                                    SpacesListChars[5] = "O";
                                    break;
                                case 6:
                                    SpacesList[6] = true;
                                    P7.Content = "O";
                                    SpacesListChars[6] = "O";
                                    break;
                                case 7:
                                    SpacesList[7] = true;
                                    P8.Content = "O";
                                    SpacesListChars[7] = "O";
                                    break;
                                case 8:
                                    SpacesList[8] = true;
                                    P9.Content = "O";
                                    SpacesListChars[8] = "O";
                                    break;
                            }
                            TakenPlace = true;
                        }
                    }

                }
                Turn.Text = "Ваш ход";
                Turn.Foreground = Brushes.YellowGreen;
            }
        }

        private void P1_Click(object sender, RoutedEventArgs e)
        {
            if (SpacesList[0] != false)
            {
                MessageBox.Show("Эта клетка уже занята!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                SpacesList[0] = true;
                P1.Content = "X";
                SpacesListChars[0] = "X";
                TakePlace();
            }
        }

        private void P2_Click(object sender, RoutedEventArgs e)
        {
            if (SpacesList[1] != false)
            {
                MessageBox.Show("Эта клетка уже занята!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                SpacesList[1] = true;
                P2.Content = "X";
                SpacesListChars[1] = "X";
                TakePlace();
            }
        }

        private void P3_Click(object sender, RoutedEventArgs e)
        {
            if (SpacesList[2] != false)
            {
                MessageBox.Show("Эта клетка уже занята!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                SpacesList[2] = true;
                P3.Content = "X";
                SpacesListChars[2] = "X";
                TakePlace();
            }
        }

        private void P4_Click(object sender, RoutedEventArgs e)
        {
            if (SpacesList[3] != false)
            {
                MessageBox.Show("Эта клетка уже занята!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                SpacesList[3] = true;
                P4.Content = "X";
                SpacesListChars[3] = "X";
                TakePlace();
            }
        }

        private void P5_Click(object sender, RoutedEventArgs e)
        {
            if (SpacesList[4] != false)
            {
                MessageBox.Show("Эта клетка уже занята!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                SpacesList[4] = true;
                P5.Content = "X";
                SpacesListChars[4] = "X";
                TakePlace();
            }
        }

        private void P6_Click(object sender, RoutedEventArgs e)
        {
            if (SpacesList[5] != false)
            {
                MessageBox.Show("Эта клетка уже занята!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                SpacesList[5] = true;
                P6.Content = "X";
                SpacesListChars[5] = "X";
                TakePlace();
            }
        }

        private void P7_Click(object sender, RoutedEventArgs e)
        {
            if (SpacesList[6] != false)
            {
                MessageBox.Show("Эта клетка уже занята!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                SpacesList[6] = true;
                P7.Content = "X";
                SpacesListChars[6] = "X";
                TakePlace();
            }
        }

        private void P8_Click(object sender, RoutedEventArgs e)
        {
            if (SpacesList[7] != false)
            {
                MessageBox.Show("Эта клетка уже занята!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                SpacesList[7] = true;
                P8.Content = "X";
                SpacesListChars[7] = "X";
                TakePlace();
            }
        }

        private void P9_Click(object sender, RoutedEventArgs e)
        {
            if (SpacesList[8] != false)
            {
                MessageBox.Show("Эта клетка уже занята!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                SpacesList[8] = true;
                P9.Content = "X";
                SpacesListChars[8] = "X";
                TakePlace();
            }
        }
    }
}