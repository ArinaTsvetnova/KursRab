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
        public int idd = AppSession.CurrentUser.ID;
        public AccPage()
        {
            InitializeComponent();
            fio.Text = AppSession.CurrentUser.Name;
            name.Text = AppSession.CurrentUser.Name;
            login.Text = AppSession.CurrentUser.Login;
            phone.Text = AppSession.CurrentUser.Phone;
            Load();
        }
        private void Load()
        {
            Rewie.ItemsSource = null;
            Aplic.ItemsSource = null;
            Rewie.ItemsSource = Core.Context.Review.Where(r => r.IDUser == AppSession.CurrentUser.ID).ToList();
            Aplic.ItemsSource = Core.Context.Application.Where(r => r.IDUser == AppSession.CurrentUser.ID).ToList();
            AppSession.CurrentUser = null;
            AppSession.CurrentUser = Core.Context.User.FirstOrDefault(u => u.ID == idd);
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите выйти?","Подтверждение",MessageBoxButton.YesNo,MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                AppSession.CurrentUser = null;
                UserInfo.user = null;
                NavigationService.Navigate(new StartPage());
            }
        }

        private void Change_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            User selectUser = btn.DataContext as User;
            NavigationService.Navigate(new ClientRedactPage(selectUser));
        }
    }
}
