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
    /// Логика взаимодействия для StartPage.xaml
    /// </summary>
    public partial class StartPage : Page
    {
        List<Service> service;
        List<User> user;
        List<UserService> uservices;
        public StartPage()
        {
            
            InitializeComponent();
            service = Core.Context.Service.ToList();
            user = Core.Context.User.ToList();
            uservices = Core.Context.UserService.ToList();

            LbBooks.ItemsSource = service;
            List<Sortir> sort = new List<Sortir>()
            {
                new Sortir
                {
                    Name = "По названию (А-Я)",
                },
                new Sortir
                {
                    Name = "По количеству людей(1-2)",
                },
                new Sortir
                {
                    Name = "-",
                }
            };
            CbSort.ItemsSource = sort;
            CbSort.DisplayMemberPath = "Name";
            CbSort.SelectedIndex = 2;

            CbGenreFilter.ItemsSource = user.Where(e => e.IDRole == 2);
            CbGenreFilter.DisplayMemberPath = "Name";
            CbGenreFilter.SelectedIndex = 11;
        }
        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Search.Text))
            {
                LbBooks.ItemsSource = service;
            }
            else
            {
                LbBooks.ItemsSource = service.Where(f => f.Name.Contains(Search.Text)).ToList();
            }
        }
        private void CbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CbSort.SelectedIndex == 0)
            {
                LbBooks.ItemsSource = null;
                LbBooks.ItemsSource = service.OrderBy(f => f.Name).ToList();
            }
            else if (CbSort.SelectedIndex == 1)
            {
                LbBooks.ItemsSource = null;
                LbBooks.ItemsSource = service.OrderByDescending(r => r.PepQuantity).ToList();
            }
            else
            { }
        }
        private void CbGenreFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LbBooks.ItemsSource = null;
            var selectedGenre = CbGenreFilter.SelectedItem as User;
            var filteredBooks = service.Where(b => b.UserService.Any(bg => bg.IDUser == selectedGenre.ID)).ToList();
            if (CbGenreFilter.SelectedIndex == 13)
            {
                LbBooks.ItemsSource = Core.Context.Service;
            }
            else { LbBooks.ItemsSource = filteredBooks; }
        }

        private void BookCard_Click(object sender, RoutedEventArgs e)
        {
            if (AppSession.CurrentUser == null)
            { MessageBox.Show("Войдите в аккаунт или зарегистрируйтесь!"); }
            else
            {
                //Button btn = sender as Button;
                //Books selectBook = btn.DataContext as Books;
                //if (selectBook == null)
                //{
                //    MessageBox.Show("Книга недоступна, попробуйте зайти позднее");
                //}
                //NavigationService.Navigate(new BookCardPage(selectBook));
                //if (NavigationService.CanGoForward)
                //{
                //    NavigationService.GoForward();
                //}
            }
        }
    }
}
