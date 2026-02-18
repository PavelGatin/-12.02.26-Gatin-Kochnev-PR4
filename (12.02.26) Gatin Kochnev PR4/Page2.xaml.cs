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
    /// Логика взаимодействия для Page2.xaml
    /// </summary>
    public partial class Page2 : Page
    {
        public Page2()
        {
            InitializeComponent();
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            double x = Convert.ToDouble(valueX.Text);
            double y = Convert.ToDouble(valueY.Text);

            double funcX = 0;
            double result = 0;

            if (shX.IsChecked == true)
            {
                funcX = Math.Sinh(x);
            }
            else if (eX.IsChecked == true)
            {
                funcX = Math.Pow(Math.E, x);
            }
            else if (x2.IsChecked == true)
            {
                funcX = Math.Pow(x, 2);
            }

            if (x / y > 0)
            {
                result = Math.Log10(funcX) + Math.Pow((Math.Pow(funcX, 2) + y), 3);
            }else if(x / y < 0)
            {
                result = Math.Log10(Math.Abs(funcX / y)) + Math.Pow((funcX + y), 3);
            }else if(x == 0)
            {
                result = Math.Pow((Math.Pow(funcX, 2) + y), 3);
            }
            else if(y == 0)
            {
                result = 0;
            }

            valueResult.Text = result.ToString();
        }

        private void Erase_Click(object sender, RoutedEventArgs e)
        {
            valueX.Text = "";
            valueY.Text = "";
            shX.IsChecked = false;
            eX.IsChecked = false;
            x2.IsChecked = false;
            valueResult.Text = "";
        }
    }
}
