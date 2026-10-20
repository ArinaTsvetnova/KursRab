using KursRab.Models;
using KursRab.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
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
        private bool isDark = false;
        public MainWindow()
        {
            InitializeComponent();
        }
        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
        }
        private void StyleChange_Click(object sender, RoutedEventArgs e)
        {
            isDark = !isDark;
            var uri = new Uri(isDark ? "Dictionary.xaml" : "Dictionary1.xaml", UriKind.Relative);
            var dict = System.Windows.Application.LoadComponent(uri) as ResourceDictionary;
            var dicts = System.Windows.Application.Current.Resources.MergedDictionaries;
            dicts.Clear();
            dicts.Add(dict);
        }

        private void Acc_Click(object sender, RoutedEventArgs e)
        {
            if (AppSession.CurrentUser == null)
            {
                MessageBox.Show("Необходимо войти в аккаунт.");
                MainFrame.Navigate(new LoginPage());
            }
            else
            {
                if (AppSession.CurrentUser.IDRole == 3)
                {
                    MainFrame.Navigate(new AccPage());
                }
                if (AppSession.CurrentUser.IDRole == 1)
                {
                    MainFrame.Navigate(new AdminPage());
                }
                if (AppSession.CurrentUser.IDRole == 2)
                {
                    MainFrame.Navigate(new MasterPage());
                }
            }
        }

        private void Main_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new StartPage());
        }
    }
}
