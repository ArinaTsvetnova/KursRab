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

            LbServices.ItemsSource = service;
            List<Sortir> sort = new List<Sortir>()
            {
                new Sortir
                {
                    Name = "По названию (А-Я)",
                },
                new Sortir
                {
                    Name = "По количеству людей(от бол. к мен.)",
                },
                new Sortir
                {
                    Name = "-",
                }
            };
            CbSort.ItemsSource = sort;
            CbSort.DisplayMemberPath = "Name";
            CbSort.SelectedIndex = 2;

            CbFilter.ItemsSource = user.Where(e => e.IDRole == 2);
            CbFilter.DisplayMemberPath = "Name";
            CbFilter.SelectedIndex = 11;
        }
        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Search.Text))
            {
                LbServices.ItemsSource = service;
            }
            else
            {
                LbServices.ItemsSource = service.Where(f => f.Name.Contains(Search.Text)).ToList();
            }
        }
        private void CbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CbSort.SelectedIndex == 0)
            {
                LbServices.ItemsSource = null;
                LbServices.ItemsSource = service.OrderBy(f => f.Name).ToList();
            }
            else if (CbSort.SelectedIndex == 1)
            {
                LbServices.ItemsSource = null;
                LbServices.ItemsSource = service.OrderByDescending(r => r.PepQuantity).ToList();
            }
            else
            { }
        }
        private void CbGenreFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LbServices.ItemsSource = null;
            var selectedMaster = CbFilter.SelectedItem as User;
            var filteredSrvice = service.Where(b => b.UserService.Any(bg => bg.IDUser == selectedMaster.ID)).ToList();
            if (CbFilter.SelectedIndex == 26)
            {
                LbServices.ItemsSource = Core.Context.Service;
            }
            else { LbServices.ItemsSource = filteredSrvice; }
        }

        private void ServiceCard_Click(object sender, RoutedEventArgs e)
        {
            if (AppSession.CurrentUser == null)
            { MessageBox.Show("Войдите в аккаунт или зарегистрируйтесь!"); }
            else { NavigationService.Navigate(new ServiceCardPage());}
        }
    }
}
