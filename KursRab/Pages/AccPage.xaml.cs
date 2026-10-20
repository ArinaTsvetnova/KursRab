using KursRab.Models;
using System;
using System.Collections.Generic;
using System.Data;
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
using static System.Net.Mime.MediaTypeNames;

namespace KursRab.Pages
{
    /// <summary>
    /// Логика взаимодействия для AccPage.xaml
    /// </summary>
    public partial class AccPage : Page
    {
        public AccPage()
        {
            InitializeComponent();
            name.Text = AppSession.CurrentUser.Name;
            login.Text = AppSession.CurrentUser.Login;
            Load();
        }
        private void Load()
        {
            Rewie.ItemsSource = null;
            Aplic.ItemsSource = null;
            Rewie.ItemsSource = Core.Context.Review.Where(r => r.IDUser == AppSession.CurrentUser.ID).ToList();
            Aplic.ItemsSource = Core.Context.Application.Where(r => r.IDUser == AppSession.CurrentUser.ID).ToList();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите удалить этот элемент?","Подтверждение",MessageBoxButton.YesNo,MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                AppSession.CurrentUser = null;
                UserInfo.kupt = null;
                NavigationService.Navigate(new StartPage());
            }
        }
    }
}
