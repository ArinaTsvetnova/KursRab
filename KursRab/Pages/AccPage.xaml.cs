using KursRab.Models;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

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
            Favorit.ItemsSource = null;
            Rewie.ItemsSource = Core.Context.Review.Where(r => r.IDUser == AppSession.CurrentUser.ID && r.Status == true).ToList();
            Aplic.ItemsSource = Core.Context.Application.Where(r => r.IDUser == AppSession.CurrentUser.ID).ToList();
            Favorit.ItemsSource = Core.Context.Favorites.Where(r => r.IDUser == AppSession.CurrentUser.ID).ToList();
            AppSession.CurrentUser = null;
            AppSession.CurrentUser = Core.Context.User.FirstOrDefault(u => u.ID == idd);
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
            NavigationService.Navigate(new ClientRedactPage(selectUser));
        }

        private void More_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Favorites selectFav = btn.DataContext as Favorites;
            Service selectService = Core.Context.Service.FirstOrDefault(s => s.ID == selectFav.IDService);
            if (selectService == null)
            {
                MessageBox.Show("Услуга недоступна, попробуйте зайти позднее");
            }
            else { NavigationService.Navigate(new ServiceCardPage(selectService)); }

        }

        private void Delove_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите удалить услугу из избранного?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Button btn = sender as Button;
                Favorites selectFav = btn.DataContext as Favorites;
                var fav = Core.Context.Favorites.Find(selectFav.ID);
                if (fav != null)
                {
                    Core.Context.Favorites.Remove(fav);
                }
                Core.Context.SaveChanges();
                Load();
                MessageBox.Show("Услуга удалёна из избранного!");
            }
        }

        private void SaveRew_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Application selectAp = btn.DataContext as Application;
            if (selectAp.IDStatus == 4)
            {
                if (selectAp == null)
                {
                    MessageBox.Show("Услуга недоступна, попробуйте зайти позднее");
                }
                else { NavigationService.Navigate(new RewievPage(selectAp)); }
                
            }
            else
            {
                MessageBox.Show("Оставить отзыв можно только после посещения студии. Мы будем рады вашему мнению, когда вы воспользуетесь этой услугой!");
            }
        }
    }
}
