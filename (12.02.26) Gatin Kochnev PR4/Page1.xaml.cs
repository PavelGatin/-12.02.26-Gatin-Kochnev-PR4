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
    /// Логика взаимодействия для Page1.xaml
    /// </summary>
    public partial class Page1 : Page
    {
        public Page1()
        {
            InitializeComponent();
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            double x = Convert.ToDouble(valueX.Text);
            double y = Convert.ToDouble(valueY.Text);
            double z = Convert.ToDouble(valueZ.Text);

            var partLeftUp = Math.Pow((8 + Math.Pow(Math.Abs(x - y), 2) + 1), (1/3));
            var partLeftDown = Math.Pow(x, 2) + Math.Pow(y, 2) + 2;
            var partLeft = partLeftUp / partLeftDown;

            var partRight1 = Math.Pow(Math.E, Math.Abs(x - y));
            var partRight2 = Math.Pow((Math.Pow(Math.Tan(z), 2) + 1), x);
            var partRight = partRight1 * partRight2;

            var result = partLeft - partRight;

            valueResult.Text = result.ToString();
        }

        private void Erase_Click(object sender, RoutedEventArgs e)
        {
            valueX.Text = "";
            valueY.Text = "";
            valueZ.Text = "";
            valueResult.Text = "";
        }
    }
}
