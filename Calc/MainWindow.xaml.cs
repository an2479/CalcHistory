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

namespace Calc
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Calculate(object sender, RoutedEventArgs e)
        {
            double n1 = double.Parse(num1.Text);
            double n2 = double.Parse(num2.Text);
            Button button = sender as Button;
            if (button.Content.ToString() == "+")
            {
                answer.Text = (n1 + n2).ToString();
            }
            if (button.Content.ToString() == "-")
            {
                answer.Text = (n1 - n2).ToString();
            }
            if (button.Content.ToString() == "*")
            {
                answer.Text = (n1 * n2).ToString();
            }
            if (button.Content.ToString() == "/")
            {
                answer.Text = (n1 / n2).ToString();
            }
            TextBox text = new TextBox();
            text.FontSize = 20;
            text.Text =n1+" "+button.Content.ToString()+" "+n2+" = " + answer.Text;
            Border border = new Border();
            border.BorderBrush = Brushes.Black;
            border.BorderThickness = new Thickness(1);
            border.Child = text;
            text.HorizontalAlignment = HorizontalAlignment.Left;
            wp.Children.Add(border);
        }
    }
}
