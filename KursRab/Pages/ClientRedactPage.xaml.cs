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
    /// Логика взаимодействия для ClientRedactPage.xaml
    /// </summary>
    public partial class ClientRedactPage : Page
    {
        public User userss { get; set; }
        private User selectUser;
        public ClientRedactPage(User b)
        {
            InitializeComponent();
            selectUser = b;
            userss = b;
            this.DataContext = this;
            privet.Text = $"Пользователь: {b.Name}";
            namee.Text = b.Name;
            loginn.Text = b.Login;
            rolee.Text = b.IDRole.ToString();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (namee.Text != userss.Name)
            {
                userss.Name = namee.Text;
                Core.Context.SaveChanges();
            }
            var user = Core.Context.User.AsNoTracking().FirstOrDefault(u => u.Login == loginn.Text);
            if (user == null)
            {
                if (loginn.Text != userss.Login && user != null)
                {
                    userss.Login = loginn.Text;
                    Core.Context.SaveChanges();
                }
            }
            else
            {
                MessageBox.Show("Пользователь с таким логином уже существует!");
                return;
            }
            if (Convert.ToInt32(rolee.Text) != userss.IDRole)
            {
                userss.IDRole = Convert.ToInt32(rolee.Text);
                Core.Context.SaveChanges();
            }
            MessageBox.Show("Пользователь изменен!");
            NavigationService.Navigate(new AdminPage());
        }
    }
}
