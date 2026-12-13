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
using static System.Net.Mime.MediaTypeNames;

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
            Review.ItemsSource = reviews.Where(r => r.IDService == selectService.ID);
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
                Button btn = sender as Button;
                Service ServiceAplic = btn.DataContext as Service;
                NavigationService.Navigate(new ApplicationPage(ServiceAplic));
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
    }
}
