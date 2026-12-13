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
using System.Security.Cryptography;

namespace KursRab.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        private int failedAttempts = 0;
        public LoginPage()
        {
            InitializeComponent();  
        }
        private User currentUser;
        private void Enter_Click(object sender, RoutedEventArgs e)
        {
            string login = TextLogin.Text.Trim();
            string password = TextPassword.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, заполните все поля.");
                return;
            }
            string hashedPassword = GetHash(TextPassword.Password);

            using (var db = new PotteryStudioEntities1())
            {
                var user = db.User.AsNoTracking().FirstOrDefault(u => u.Login == TextLogin.Text);
                if (user == null)
                {
                    MessageBox.Show("Пользователь с таким логином не найден.");
                    return;
                }
                if (user.Password != GetHash(TextPassword.Password))
                {
                    failedAttempts = failedAttempts + 1;

                    if (failedAttempts >= 3)
                    {
                        MessageBox.Show("Слишком много неудачных попыток. Введите капчу.");
                        CaptchaSwitch();
                        CaptchaChange();
                    }
                    else
                    {
                        MessageBox.Show($"Неверный пароль. Осталось попыток: {3 - failedAttempts}");
                    }
                    return;
                }
                MessageBox.Show("Вы успешно вошли в аккаунт!");
                AppSession.CurrentUser = user;
                    if (AppSession.CurrentUser != null)
                    {
                        switch (AppSession.CurrentUser.IDRole)
                        {
                            case 0: // Никто
                                break;
                            case 1: // Админ
                                NavigationService.Navigate(new AdminPage());
                                break;
                            case 2: // Мастер
                                NavigationService.Navigate(new MasterPage());
                                break;
                            case 3: // Клиент
                                NavigationService.Navigate(new AccPage());
                                break;
                        }
                    }
            }
        }
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            pas.Visibility = Visibility.Visible;
            Enter.Visibility = Visibility.Collapsed;
            Back.Visibility = Visibility.Collapsed;
            Back2.Visibility = Visibility.Visible;
        }
        private void Back2_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TextLogin.Text) || string.IsNullOrEmpty(TextPassword.Password) || string.IsNullOrEmpty(TextPassword2.Password))
            {
                MessageBox.Show("Все поля обязательны к заполнению!");
                return;
            }
            string hashedPass = GetHash(TextPassword.Password);
            User user = Core.Context.User.FirstOrDefault(u => u.Login == TextLogin.Text);
            if (user == null)
            {
                MessageBox.Show("Пользователь с таким логином не найден!");
                return;
            }
            else if (TextPassword.Password != TextPassword2.Password)
            {
                MessageBox.Show("Пароли не совпадают!");
            }
            else if (user.Password == GetHash(TextPassword.Password) || user.Password == GetHash(TextPassword2.Password))
            {
                MessageBox.Show("Пароль никак не изменён!");
            }
            else
            {
                user.Password = GetHash(TextPassword2.Password);
                Core.Context.SaveChanges();
                MessageBox.Show("Пароль успешно изменен!");
                AppSession.CurrentUser = user;
                if (AppSession.CurrentUser != null)
                {
                    switch (AppSession.CurrentUser.IDRole)
                    {
                        case 0: // Никто
                            break;
                        case 1: // Админ
                            NavigationService.Navigate(new AdminPage());
                            break;
                        case 2: // Мастер
                            NavigationService.Navigate(new MasterPage());
                            break;
                        case 3: // Клиент
                            NavigationService.Navigate(new AccPage());
                            break;
                    }
                }
                pas.Visibility = Visibility.Collapsed;
                Back.Visibility = Visibility.Visible;
                Back2.Visibility = Visibility.Collapsed;
            }
        }

        private void ToReg_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegPage());
        }
        public static string GetHash(String password)
        {
            using (var hash = SHA1.Create())
            {
                return
                string.Concat(hash.ComputeHash(Encoding.UTF8.GetBytes(password)).Select(x =>x.ToString("X2")));
            }
        }
        public void CaptchaSwitch()
        {
            switch (captcha.Visibility)
            {
                case Visibility.Visible:
                    TextLogin.Clear();
                    TextPassword.Clear();

                    captcha.Visibility = Visibility.Hidden;
                    captchaInput.Visibility = Visibility.Hidden;
                    labelCaptcha.Visibility = Visibility.Hidden;
                    submitCaptcha.Visibility = Visibility.Hidden;

                    labelLogin.Visibility = Visibility.Visible;
                    labelPass.Visibility = Visibility.Visible;
                    TextLogin.Visibility = Visibility.Visible;
                    TextPassword.Visibility = Visibility.Visible;

                    Back.Visibility = Visibility.Visible;
                    Enter.Visibility = Visibility.Visible;
                    reg.Visibility = Visibility.Visible;
                    return;
                case Visibility.Hidden:
                    captcha.Visibility = Visibility.Visible;
                    captchaInput.Visibility = Visibility.Visible;
                    labelCaptcha.Visibility = Visibility.Visible;
                    submitCaptcha.Visibility = Visibility.Visible;

                    labelLogin.Visibility = Visibility.Hidden;
                    labelPass.Visibility = Visibility.Hidden;
                    TextLogin.Visibility = Visibility.Hidden;
                    TextPassword.Visibility = Visibility.Hidden;

                    Back.Visibility = Visibility.Hidden;
                    Enter.Visibility = Visibility.Hidden;
                    reg.Visibility = Visibility.Hidden;
                    return;
            }
        }
        public void CaptchaChange()

        {
            String allowchar = " ";
            allowchar = "A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,V,W,X,Y,Z";
            allowchar += "a,b,c,d,e,f,g,h,i,j,k,l,m,n,o,p,q,r,s,t,u,v,w,y,z";
            allowchar += "1,2,3,4,5,6,7,8,9,0";
            char[] a = { ',' };
            String[] ar = allowchar.Split(a);
            String pwd = "";
            string temp = "";
            Random r = new Random();

            for (int i = 0; i < 6; i++)
            {
                temp = ar[(r.Next(0, ar.Length))];
                pwd += temp;
            }
            captcha.Text = pwd;
        }
        private void submitCaptcha_Click(object sender, RoutedEventArgs e)
        {
            if (captchaInput.Text != captcha.Text)
            {
                MessageBox.Show("Неверно введена капча", "Ошибка");
                CaptchaChange();

            }
            else
            {
                MessageBox.Show("Капча введена успешно, можете продолжить авторизацию", "Успех");
                CaptchaSwitch();
                failedAttempts = 0;
            }
        }
        private void textBox_PreviewExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Command == ApplicationCommands.Copy ||
            e.Command == ApplicationCommands.Cut ||
            e.Command == ApplicationCommands.Paste)
            {
                e.Handled = true;
            }
        }
    }
}
