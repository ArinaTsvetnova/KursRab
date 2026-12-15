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
            if (!(e.Content is Page page)) return;
            this.Title = $"Домик для глины - {page.Title}";
            if (e.Content is Pages.StartPage)
            {
                if (AppSession.CurrentUser != null)
                {
                    Acc.Visibility = Visibility.Visible;
                    Aft.Visibility = Visibility.Collapsed;
                }
                else
                {
                    Aft.Visibility = Visibility.Visible;
                    Acc.Visibility = Visibility.Collapsed;
                }
                Main.Visibility = Visibility.Collapsed;
            }
            else if (e.Content is Pages.LoginPage)
            {
                Aft.Visibility = Visibility.Collapsed;
                Main.Visibility = Visibility.Visible;
            }
            else if (e.Content is Pages.RegPage)
            {
                Aft.Visibility = Visibility.Visible;
                Main.Visibility = Visibility.Visible;
            }
            else if (e.Content is Pages.AccPage)
            {
                Aft.Visibility = Visibility.Collapsed;
                Acc.Visibility = Visibility.Collapsed;
                Main.Visibility = Visibility.Visible;
            }
            else if (e.Content is Pages.AdminPage)
            {
                Aft.Visibility = Visibility.Collapsed;
                Acc.Visibility = Visibility.Collapsed;
                Main.Visibility = Visibility.Visible;
            }
            else if (e.Content is Pages.MasterPage)
            {
                Aft.Visibility = Visibility.Collapsed;
                Acc.Visibility = Visibility.Collapsed;
                Main.Visibility = Visibility.Visible;
            }
            else
            {
                Main.Visibility = Visibility.Visible;
                if (AppSession.CurrentUser != null)
                {
                    Acc.Visibility = Visibility.Visible;
                    Aft.Visibility = Visibility.Collapsed;
                }
                else
                {
                    Acc.Visibility = Visibility.Collapsed;
                }
            }           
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
            if (AppSession.CurrentUser != null)
            {
                if (AppSession.CurrentUser.IDRole == 1)
                {
                    MainFrame.Navigate(new AdminPage());
                }
                else if (AppSession.CurrentUser.IDRole == 2)
                {
                    MainFrame.Navigate(new MasterPage());
                }
                else if (AppSession.CurrentUser.IDRole == 3)
                {
                    MainFrame.Navigate(new AccPage());
                }
            }     
        }

        private void Main_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new StartPage());
        }

        private void Aft_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new LoginPage());
        }
    }
}
