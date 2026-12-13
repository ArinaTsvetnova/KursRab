using KursRab.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography;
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
    /// Логика взаимодействия для RegPage.xaml
    /// </summary>
    public partial class RegPage : Page
    {
        public RegPage()
        {
            InitializeComponent();
        }
        private void Reg_Click(object sender, RoutedEventArgs e)
        {
            string N = name.Text;
            string L = login.Text;
            string P = GetHash(password.Password);
            PotteryStudioEntities1 db = new PotteryStudioEntities1();
            {
                var user = db.User.AsNoTracking().FirstOrDefault(u => u.Login == L);
                if (user != null)

                {
                    MessageBox.Show("Пользователь с таким логином уже существует!");
                    return;
                }
            }
            if (string.IsNullOrWhiteSpace(N) || string.IsNullOrWhiteSpace(L) || string.IsNullOrWhiteSpace(P))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
            else if (password.Password != password2.Password)
            {
                MessageBox.Show("Ваши пароли не совпадают!");
                return;
            }
            else if (!IsValidPhoneNumber(phone.Text))
            {
                MessageBox.Show("Введите номер телефона в формате +79999999999!");
                return;
            }
            else
            {
                List<User> users = Core.Context.User.ToList();
                User newUser = new User // создание нового пользователя
                {
                    Name = N,
                    Login = L,
                    Password = P,
                    IDRole = 3,
                    Phone = phone.Text
                };

                Core.Context.User.Add(newUser);
                Core.Context.SaveChanges();
                AppSession.CurrentUser = newUser;
                UserInfo.user = newUser;
                login.Clear();
                password.Clear();
                name.Clear();
                phone.Clear();
                MessageBox.Show("Пользователь успешно зарегистрирован!");
                NavigationService.Navigate(new AccPage());
            }  
        }
        public static string GetHash(String password)
        {
            using (var hash = SHA1.Create())
            {
                return
                string.Concat(hash.ComputeHash(Encoding.UTF8.GetBytes(password)).Select(x => x.ToString("X2")));
            }
        }
        private bool IsValidPhoneNumber(string phone)
        {
            string pattern = @"^\+7\d{10}$";
            return Regex.IsMatch(phone, pattern);
        }
    }
}
