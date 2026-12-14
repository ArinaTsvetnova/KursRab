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
    /// Логика взаимодействия для MasterPage.xaml
    /// </summary>
    public partial class MasterPage : Page
    {
        public int idd = AppSession.CurrentUser.ID;
        public MasterPage()
        {
            InitializeComponent();
            fio.Text = AppSession.CurrentUser.Name;
            name.Text = AppSession.CurrentUser.Name;
            login.Text = AppSession.CurrentUser.Login;
            phone.Text = AppSession.CurrentUser.Phone;
            Load();
        }
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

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
            NavigationService.Navigate(new MasterRedactPage(selectUser));
        }
        private void Load()
        {
            Aplic.ItemsSource = null;
            work.ItemsSource = null;
            Aplic.ItemsSource = Core.Context.Application.Where(r => r.IDMaster == AppSession.CurrentUser.ID).OrderBy(r => r.Data).ToList();
            work.ItemsSource = Core.Context.WorkDay.Where(w => w.IDUser == AppSession.CurrentUser.ID && w.Data >= DateTime.Now).OrderBy(r => r.Data).ToList();
            AppSession.CurrentUser = null;
            AppSession.CurrentUser = Core.Context.User.FirstOrDefault(u => u.ID == idd);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите удалить занятие из расписания?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Button btn = sender as Button;
                WorkDay selectWD = btn.DataContext as WorkDay;
                var wd = Core.Context.WorkDay.Find(selectWD.ID);
                if (wd != null)
                {
                    Core.Context.WorkDay.Remove(wd);
                }
                Core.Context.SaveChanges();
                Load();
                MessageBox.Show("Услуга удалёна из избранного!");
            }
        }

        private void New_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new NewWorkDayPage());
        }
    }
}
