using KursRab.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
    /// Логика взаимодействия для ServicePage.xaml
    /// </summary>
    public partial class ServicePage : Page
    {
        int a;
        int b;
        public ServicePage()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(name.Text) || !string.IsNullOrWhiteSpace(price.Text) || !string.IsNullOrWhiteSpace(text.Text) || !string.IsNullOrWhiteSpace(pep.Text))
            {
                if (!int.TryParse(price.Text, out a) || !int.TryParse(pep.Text, out b))
                { MessageBox.Show("Введите некоторые данные числом, а не буквами!"); }
                else
                {
                    Service ser = new Service
                    {
                        Name = name.Text,
                        Image = null,
                        Price = Convert.ToInt32(price.Text),
                        Description = text.Text,
                        PepQuantity = Convert.ToInt32(pep.Text),
                        Status = true
                    };
                    Core.Context.Service.Add(ser);
                    Core.Context.SaveChanges();
                    MessageBox.Show($"Новая услуга создана!");
                    NavigationService.Navigate(new AdminPage());

                    UserService usser = new UserService
                    {
                        IDUser = 17,
                        IDService = ser.ID
                    };
                    Core.Context.UserService.Add(usser);
                    Core.Context.SaveChanges();
                }
            }
            else { MessageBox.Show($"Все поля должны быть заполнены!"); }
            
        }
    }
}
