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

namespace KursRab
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
        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
        }
        private void StyleChange_Click(object sender, RoutedEventArgs e)
        {
            if (StyleChange1.Visibility == Visibility.Hidden)
            {
                var uri1 = new Uri("Dictionary1.xaml", UriKind.Relative);
                ResourceDictionary resourceDict = System.Windows.Application.LoadComponent(uri1) as ResourceDictionary;
                System.Windows.Application.Current.Resources.Clear();
                System.Windows.Application.Current.Resources.MergedDictionaries.Add(resourceDict);
                StyleChange.Visibility = Visibility.Hidden;
                StyleChange1.Visibility = Visibility.Visible;
            }
        }
        private void StyleChange1_Click(object sender, RoutedEventArgs e)
        {
            if (StyleChange.Visibility == Visibility.Hidden)
            {
                var uri1 = new Uri("Dictionary.xaml", UriKind.Relative);
                ResourceDictionary resourceDict = System.Windows.Application.LoadComponent(uri1) as ResourceDictionary;
                System.Windows.Application.Current.Resources.Clear();
                System.Windows.Application.Current.Resources.MergedDictionaries.Add(resourceDict);
                StyleChange1.Visibility = Visibility.Hidden;
                StyleChange.Visibility = Visibility.Visible;
            }

        }
    }
}
