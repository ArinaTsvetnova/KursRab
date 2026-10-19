using KursRab.Models;
using System;
using System.Collections.Generic;
using System.Data.Common;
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
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();
            Client.ItemsSource = Core.Context.User.Where(u => u.IDRole == 3).ToList();
            Master.ItemsSource = Core.Context.User.Where(u => u.IDRole == 2).ToList();
            Aplic.ItemsSource = Core.Context.Application.ToList();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                AppSession.CurrentUser = null;
                UserInfo.kupt = null;
                NavigationService.Navigate(new StartPage());
            }
        }

        private void Delite_Click(object sender, RoutedEventArgs e)
        {
            
            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите удалить этого пользователя?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Button button = sender as Button;

                var usserr = button.DataContext as User;

                if (usserr != null)
                {
                    int userId = usserr.ID;
                }
                var workday = Core.Context.WorkDay.Where(a => a.IDUser == usserr.ID).ToList();
                Core.Context.WorkDay.RemoveRange(workday);

                var userser = Core.Context.UserService.Where(a => a.IDUser == usserr.ID).ToList();
                Core.Context.UserService.RemoveRange(userser);

                var applications = Core.Context.Application.Where(a => a.IDUser == usserr.ID).ToList();
                Core.Context.Application.RemoveRange(applications);

                var reviews = Core.Context.Review.Where(a => a.IDUser == usserr.ID).ToList();
                Core.Context.Review.RemoveRange(reviews);

                var userr = Core.Context.User.Where(a => a.ID == usserr.ID).ToList();
                Core.Context.User.RemoveRange(userr);

                var user = Core.Context.User.Find(usserr.ID);
                if (user != null)
                {
                    Core.Context.User.Remove(user);
                }

                Core.Context.SaveChanges();
                MessageBox.Show("Пользователь успешно удалён!");
            }
        }

        private void DeliteM_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите удалить этого мастера?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Button button = sender as Button;

                var masterr = button.DataContext as User;

                if (masterr != null)
                {
                    int userId = masterr.ID;
                }
                var applications = Core.Context.Application.Where(a => a.IDUser == masterr.ID).ToList();
                Core.Context.Application.RemoveRange(applications);

                var reviews = Core.Context.Review.Where(a => a.IDUser == masterr.ID).ToList();
                Core.Context.Review.RemoveRange(reviews);

                var userr = Core.Context.User.Where(a => a.ID == masterr.ID).ToList();
                Core.Context.User.RemoveRange(userr);

                var user = Core.Context.User.Find(masterr.ID);
                if (user != null)
                {
                    Core.Context.User.Remove(user);
                }

                Core.Context.SaveChanges();
                MessageBox.Show("Пользователь успешно удалён!");
            }
        }

        private void StatChange_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            var applic = button.DataContext as Application;

            if (applic != null)
            {
                int userId = applic.ID;
            }
            var application = Core.Context.Application.FirstOrDefault(a => a.ID == applic.ID);
            if (application != null && application.Status == true)
            {
                application.Status = false;
                MessageBox.Show("Статус изменён!");
                Core.Context.SaveChanges();
            }
            else if (application != null && application.Status == true)
            {
                application.Status = true;
                MessageBox.Show("Статус изменён!");
                Core.Context.SaveChanges();
            }
        }
    }
}
