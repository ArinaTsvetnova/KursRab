using KursRab.Models;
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

namespace KursRab.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();  
        }
        private int failedAttempts = 0;
        private User currentUser;
        private void Enter_Click(object sender, RoutedEventArgs e)
        {
            string login = TextLogin.Text.Trim();
            string password = TextPassword.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, заполните все поля.");
                return;
            }
            var user = Core.Context.User.FirstOrDefault(u => u.Login == login);
            if (user == null)
            {
                MessageBox.Show("Пользователь с таким логином не найден.");
                return;
            }
            if (user.Password != password)
            {
                MessageBox.Show("Неверный пароль.");
                return;
            }
            AppSession.CurrentUser = user;
            if (AppSession.CurrentUser != null)
            {
                //switch (AppSession.CurrentUser.Role)
                //{
                //    case 0: // Никто
                //        break;
                //    case 1: // Админ
                //        NavigationService.Navigate(new MasterPageView());
                //        break;
                //    case 2: // Мастер
                //        NavigationService.Navigate(new ManagerPageView());
                //        break;
                //    case 3: // Клиент
                //        NavigationService.Navigate(new AdminPageView());
                //        break;
                //}
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            TextLogin.Clear();
            TextPassword.Clear();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new StartPage());
        }
    }
}
