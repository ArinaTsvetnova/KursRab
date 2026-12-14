using KursRab.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
        public User us { get; set; }
        private User selectUser;
        public int idrole;
        public ClientRedactPage(User b)
        {
            InitializeComponent();
            if (AppSession.CurrentUser.IDRole == 3)
            {
                ToAdmin.Visibility = Visibility.Collapsed;
                privet.Text = $"Пользователь: {AppSession.CurrentUser.Name}";
                name.Text = AppSession.CurrentUser.Name;
                login.Text = AppSession.CurrentUser.Login;
                phone.Text = AppSession.CurrentUser.Phone;
                List<Role> r = Core.Context.Role.ToList();
                role.ItemsSource = r;
                role.DisplayMemberPath = "Name";
                role.SelectedIndex = 2;
                us = Core.Context.User.FirstOrDefault(u => u.ID == AppSession.CurrentUser.ID);
                userss = Core.Context.User.FirstOrDefault(u => u.ID == AppSession.CurrentUser.ID);
            }
            else if (AppSession.CurrentUser.IDRole == 1)
            {
                ToAdmin.Visibility = Visibility.Visible;
                selectUser = b;
                userss = b;
                this.DataContext = this;
                privet.Text = $"Пользователь: {b.Name}";
                name.Text = b.Name;
                login.Text = b.Login;
                phone.Text = b.Phone;
                List<Role> r = Core.Context.Role.ToList();
                role.ItemsSource = r;
                role.DisplayMemberPath = "Name";
                role.SelectedIndex = 2;
                us = b;
            } 
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var user = Core.Context.User.AsNoTracking().FirstOrDefault(u => u.Login == login.Text);
            var phon = Core.Context.User.AsNoTracking().FirstOrDefault(u => u.Phone == phone.Text);
            if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(login.Text) || string.IsNullOrWhiteSpace(phone.Text))
            {
                MessageBox.Show("Все поля обязательно должны быть заполнены!");
            }
            else if (name.Text != userss.Name || name.Text != us.Name)
            {
                userss.Name = name.Text;
                us.Name = name.Text;
                Core.Context.SaveChanges();
            }           
            else if (login.Text != userss.Login || login.Text != us.Login)
            {
                if (user != null)
                {
                    MessageBox.Show("Пользователь с таким логином уже существует!");
                    return;
                }
                else
                {  
                    userss.Login = login.Text;
                    us.Login = login.Text;
                    Core.Context.SaveChanges();
                }
            }
            else if (idrole != userss.IDRole)
            {
                userss.IDRole = idrole;
                Core.Context.SaveChanges();
            }
            else if (phone.Text != userss.Phone || phone.Text != us.Phone)
            {
                if (phon != null)
                {
                    MessageBox.Show("Пользователь с таким номером телефона уже существует!");
                    return;
                }
                else if (!IsValidPhoneNumber(phone.Text))
                {
                    MessageBox.Show("Введите номер телефона в формате +79999999999!");
                    return;
                }
                else
                {
                    userss.Phone = phone.Text;
                    us.Phone = phone.Text;
                    Core.Context.SaveChanges();
                }
            }
            else
            {
                MessageBox.Show("Изменения сохранениы!");
                if (AppSession.CurrentUser.IDRole == 3)
                {
                    NavigationService.Navigate(new AccPage());
                }
                else if (AppSession.CurrentUser.IDRole == 1)
                {
                    NavigationService.Navigate(new AdminPage());
                }
            }
        }

        private void role_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectRole = role.SelectedItem as Role;
            idrole = selectRole.ID;
        }
        private bool IsValidPhoneNumber(string phone)
        {
            string pattern = @"^\+7\d{10}$";
            return Regex.IsMatch(phone, pattern);
        }
    }
}
