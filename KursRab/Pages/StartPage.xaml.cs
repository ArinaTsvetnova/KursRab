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
            service = Core.Context.Service.Where(s => s.Status == true).ToList();
            if (AppSession.CurrentUser != null && AppSession.CurrentUser.IDRole == 1)
            {
                service = Core.Context.Service.ToList();
            }
            user = Core.Context.User.ToList();
            uservices = Core.Context.UserService.ToList();

            LbServices.ItemsSource = service;
            List<Ssort> sort = new List<Ssort>()
            {
                new Ssort
                {
                    Name = "Все услуги",
                },
                new Ssort
                {
                    Name = "По названию (А-Я)",
                },
                 new Ssort
                {
                    Name = "По цене(от мен. к бол.)",
                },
                new Ssort
                {
                    Name = "По количеству людей(от бол. к мен.)",
                },
                new Ssort
                {
                    Name = "По количеству людей(от мен. к бол.)",
                }
            };
            CbSort.ItemsSource = sort;
            CbSort.DisplayMemberPath = "Name";
            CbSort.SelectedIndex = 0;

            List<Filtr> filtr = new List<Filtr>()
            {
                new Filtr
                {
                    Name = "Все мастера",
                },
                new Filtr
                {
                    Name = "Анна",
                },
                new Filtr
                {
                    Name = "Яна",
                },
                new Filtr
                {
                    Name = "Милена",
                }
            };
            CbFilter.ItemsSource = filtr;
            CbFilter.DisplayMemberPath = "Name";
            CbFilter.SelectedIndex = 0;
            Load();
        }
        private void CbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CbSort.SelectedIndex == 0)
            {
                LbServices.ItemsSource = null;
                LbServices.ItemsSource = service;
            }
            else if (CbSort.SelectedIndex == 1)
            {
                LbServices.ItemsSource = null;
                LbServices.ItemsSource = service.OrderBy(f => f.Name).ToList();
            }
            else if (CbSort.SelectedIndex == 2)
            {
                LbServices.ItemsSource = null;
                LbServices.ItemsSource = service.OrderBy(r => r.Price).ToList();
            }
            else if (CbSort.SelectedIndex == 3)
            {
                LbServices.ItemsSource = null;
                LbServices.ItemsSource = service.OrderByDescending(r => r.PepQuantity).ToList();
            }
            else if (CbSort.SelectedIndex == 4)
            {
                LbServices.ItemsSource = null;
                LbServices.ItemsSource = service.OrderBy(r => r.PepQuantity).ToList();
            }
            else
            { }
        }
        private void CbGenreFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CbFilter.SelectedIndex == 0)
            {
                LbServices.ItemsSource = null;
                LbServices.ItemsSource = service;
            }
            else if (CbFilter.SelectedIndex == 1)
            {
                LbServices.ItemsSource = null;
                LbServices.ItemsSource = service.Where(b => b.UserService.Any(bg => bg.IDUser == 15)).ToList();
            }
            else if (CbFilter.SelectedIndex == 2)
            {
                LbServices.ItemsSource = null;
                LbServices.ItemsSource = service.Where(b => b.UserService.Any(bg => bg.IDUser == 16)).ToList();
            }
            else if (CbFilter.SelectedIndex == 3)
            {
                LbServices.ItemsSource = null;
                LbServices.ItemsSource = service.Where(b => b.UserService.Any(bg => bg.IDUser == 17)).ToList();
            }
        }

        private void ServiceCard_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Service selectService = btn.DataContext as Service;
            if (selectService == null)
            {
                MessageBox.Show("Услуга недоступна, попробуйте зайти позднее");
            }
            NavigationService.Navigate(new ServiceCardPage(selectService));
        }

        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Search.Text))
            {
                LbServices.ItemsSource = service;
            }
            else
            {
                LbServices.ItemsSource = service.Where(f => f.Name.ToLower().Contains(Search.Text.ToLower())).ToList();
            }
        }
        public void Load()
        {
            LbServices.ItemsSource = null;
            LbServices.ItemsSource = service;
        }
    }
}
