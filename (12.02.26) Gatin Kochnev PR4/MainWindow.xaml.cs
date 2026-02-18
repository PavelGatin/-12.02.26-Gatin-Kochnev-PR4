using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _12._02._26__Gatin_Kochnev_PR4
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private int currentPage = 1;

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите закрыть приложение?", "Закрыть приложение?", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
            else if (result == MessageBoxResult.No)
            {

            }
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if(currentPage >= 3)
            {
                return;
            }

            currentPage++;
            UpdatePage();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (currentPage <= 1)
            {
                return;
            }

            currentPage--;
            UpdatePage();
        }

        private void UpdatePage()
        {
            switch (currentPage)
            {
                case 1:
                    MainFrame.Navigate(new Uri("Page1.xaml", UriKind.Relative));
                break;

                case 2:
                    MainFrame.Navigate(new Uri("Page2.xaml", UriKind.Relative));
                break;

                case 3:
                    MainFrame.Navigate(new Uri("Page3.xaml", UriKind.Relative));
                break;
            }
        }
    }
}
