using KursRab.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KursRab.Pages
{
    /// <summary>
    /// Логика взаимодействия для ServiceRedactPage.xaml
    /// </summary>
    public partial class ServiceRedactPage : Page
    {
        public Service services { get; set; }
        private Service selectServ;
        public int idrole;
        public bool st;
        public int ts;
        int a;
        int b;
        public ServiceRedactPage(Service c)
        {
            InitializeComponent();
            selectServ = c;
            services = c;
            this.DataContext = this;
            name.Text = selectServ.Name;
            price.Text = selectServ.Price.ToString();
            text.Text = selectServ.Description;
            pep.Text = selectServ.PepQuantity.ToString();
            if (selectServ.Status == true)
            {
                ts = 1;
            }
            else if(selectServ.Status == false)
            {
                ts = 0;
            }
            List<Stat> filtr = new List<Stat>()
            {
                new Stat
                {
                    Name = "False",
                },
                new Stat
                {
                    Name = "True",
                }
            };
            status.ItemsSource = filtr;
            status.DisplayMemberPath = "Name";
            status.SelectedIndex = ts;
        }

        private void status_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (status.SelectedIndex == 0)
            {
                st = false;
            }
            else if (status.SelectedIndex == 1)
            {
                st = true;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            int newPriceValue = Convert.ToInt32(price.Text);
            int newPepValue = Convert.ToInt32(pep.Text);
            if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(price.Text) || string.IsNullOrWhiteSpace(text.Text) || string.IsNullOrWhiteSpace(pep.Text))
            {
                MessageBox.Show("Не все поля заполнены!");
            }
            else if (name.Text != selectServ.Name)
            {
                selectServ.Name = name.Text;
                Core.Context.SaveChanges();
            }
            else if (text.Text != selectServ.Description)
            {
                selectServ.Description = text.Text;
                Core.Context.SaveChanges();
            }
            else if (st != selectServ.Status)
            {
                selectServ.Status = st;
                Core.Context.SaveChanges();
            }
            if (selectServ.Price != newPriceValue)
            {
                selectServ.Price = newPriceValue;
                Core.Context.SaveChanges();
            }
            if (selectServ.PepQuantity != newPepValue)
            {
                selectServ.PepQuantity = newPepValue;
                Core.Context.SaveChanges();
            }

            NavigationService.Navigate(new AdminPage());
        }
    }
}
