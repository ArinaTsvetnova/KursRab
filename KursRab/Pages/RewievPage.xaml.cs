using KursRab.Models;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace KursRab.Pages
{
    /// <summary>
    /// Логика взаимодействия для RewievPage.xaml
    /// </summary>
    public partial class RewievPage : Page
    {
        private Application selectAp;
        public Application applic { get; set; }
        public RewievPage(Application a)
        {
            InitializeComponent();
            selectAp = a;
            applic = a;
            this.DataContext = this;
            name.Text = AppSession.CurrentUser.Name;
            service.Text = selectAp.Service.Name;
            text.Text = "-";
        }

        private void Go_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(text.Text))
            {
                Review aplic = new Review
                {
                    IDUser = AppSession.CurrentUser.ID,
                    IDService = selectAp.IDService,
                    Text = text.Text,
                    Status = true
                };
                Core.Context.Review.Add(aplic);
                Core.Context.SaveChanges();
                MessageBox.Show($"Ваш отзыв отправлен!");
                NavigationService.Navigate(new AccPage());
            }
            else { MessageBox.Show($"Напишите отзыв!"); }
        }
    }
}
