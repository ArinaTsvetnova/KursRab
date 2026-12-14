using KursRab.Models;
//using Microsoft.Office.Interop.Word;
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
using static System.Net.Mime.MediaTypeNames;
using WPFPage = System.Windows.Controls;
using OfficePage = Microsoft.Office.Interop.Word;

namespace KursRab.Pages
{
    /// <summary>
    /// Логика взаимодействия для ServiceCardPage.xaml
    /// </summary>
    public partial class ServiceCardPage : Page
    {
        private Service selectService;
        public Service service {  get; set; }
        List<Review> reviews = Core.Context.Review.ToList();
        public ServiceCardPage(Service c)
        {
            InitializeComponent();
            if (AppSession.CurrentUser != null && AppSession.CurrentUser.IDRole == 1)
            {
                Review.Visibility = Visibility.Hidden;
                Review2.Visibility = Visibility.Visible;
            }
            else
            {
                Review.Visibility = Visibility.Visible;
                Review2.Visibility = Visibility.Hidden;
            }
            selectService = c;
            service = c;
            name.Text = selectService.Name;
            this.DataContext = this;
            price.Text = $"Цена: {selectService.Price} p.";
            pep.Text = $"Максимальное количество людей: {selectService.PepQuantity}";
            description.Text = $"Описание: {selectService.Description}";
            if (AppSession.CurrentUser != null && AppSession.CurrentUser.IDRole == 1 && selectService.Status == true)
            {
                Block.Visibility = Visibility.Visible;
            }
            else if (AppSession.CurrentUser != null && AppSession.CurrentUser.IDRole == 1 && selectService.Status == false)
            {
                Unblock.Visibility = Visibility.Visible;
            }
            Review.ItemsSource = reviews.Where(r => r.IDService == selectService.ID && r.Status == true);
            Review2.ItemsSource = reviews.Where(r => r.IDService == selectService.ID);
        }
        private void Block_Click(object sender, RoutedEventArgs e)
        {
            Core.Context.Service.First(u => u.ID == selectService.ID).Status = false;
            Core.Context.SaveChanges();
        }
        private void Unblock_Click(object sender, RoutedEventArgs e)
        {
            Core.Context.Service.First(u => u.ID == selectService.ID).Status = true;
            Core.Context.SaveChanges();
        }
        private void Send_Click(object sender, RoutedEventArgs e)
        {
            if (AppSession.CurrentUser == null)
            {
                MessageBox.Show("Авторизуйтесь для использования функции!");
            }
            else
            {
                NavigationService.Navigate(new ApplicationPage(selectService));
            }
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (AppSession.CurrentUser == null)
            {
                MessageBox.Show("Авторизуйтесь для использования функции!");
            }
            else
            {
                Favorites servic = new Favorites
                {
                    IDUser = AppSession.CurrentUser.ID,
                    IDService = selectService.ID
                };
                Core.Context.Favorites.Add(servic);
                Core.Context.SaveChanges();
                MessageBox.Show("Услуга добавлена в избранное!♥");
            }           
        }

        private void bblock_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Review selectRev = btn.DataContext as Review;
            if (selectRev.Status == true)
            {
                selectRev.Status = false;
                Core.Context.SaveChanges();
            }
            else
            {
                MessageBox.Show("Отзыв уже заблокирован!");
            }
        }

        private void uunblock_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Review selectRev = btn.DataContext as Review;
            if (selectRev.Status == false)
            {
                selectRev.Status = true;
                Core.Context.SaveChanges();
            }
            else
            {
                MessageBox.Show("Отзыв уже разблокирован!");
            }
        }
    }
}
