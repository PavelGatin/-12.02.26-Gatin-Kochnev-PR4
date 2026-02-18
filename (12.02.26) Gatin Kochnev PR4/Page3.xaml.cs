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

namespace _12._02._26__Gatin_Kochnev_PR4.Pages
{
    /// <summary>
    /// Логика взаимодействия для Page3.xaml
    /// </summary>
    public partial class Page3 : Page
    {
        public Page3()
        {
            InitializeComponent();
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            double x = Convert.ToDouble(valueX.Text);
            double result = 0;

            double x0 = -0.75;
            double a = 1.5;
            double b = 1.2;

            double y = 1.2 * Math.Pow((a - b), 3) * Math.Pow(Math.E, Math.Pow(x, 2)) + x;

            result = y;

            valueResult.Text = result.ToString();
        }

        private void Erase_Click(object sender, RoutedEventArgs e)
        {
            valueX.Text = "";
            valueResult.Text = "";
        }
    }
}
