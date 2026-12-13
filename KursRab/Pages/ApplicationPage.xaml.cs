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
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KursRab.Pages
{
    /// <summary>
    /// Логика взаимодействия для ApplicationPage.xaml
    /// </summary>
    public partial class ApplicationPage : Page
    {
        private Service selectService;
        public Service services { get; set; }
        public int idmas;
        public int idtime;
        public int idpay;
        public ApplicationPage(Service a)
        {
            InitializeComponent();
            selectService = a;
            services = a;
            this.DataContext = this;
            name.Text = AppSession.CurrentUser.Name;
            service.Text = selectService.Name;
            text.Text = "-";
            if (selectService.ID == 1)
            {
                pep.Text = "1";
                pep.IsReadOnly = true;
            }
            else if (selectService.ID == 4)
            {
                pep.Text = "2";
                pep.IsReadOnly = true;
            }
            DateTime startDate = new DateTime(2026, 1, 1);
            DateTime endDate = DateTime.Today;

            Calendar.BlackoutDates.Add(new CalendarDateRange(startDate, endDate));
            List<User> mas = Core.Context.User.Where(u => Core.Context.UserService.Any(us => us.IDUser == u.ID && us.IDService == selectService.ID)).ToList();
            master.ItemsSource = mas;
            master.DisplayMemberPath = "Name";
            master.SelectedIndex = 0;

            List<Pay> pp = Core.Context.Pay.ToList();
            pay.ItemsSource = pp;
            pay.DisplayMemberPath = "Name";
            pay.SelectedIndex = 0;

            List<DayTime> t = Core.Context.DayTime.ToList();
            time.ItemsSource = t;
            time.DisplayMemberPath = "Name";
            time.SelectedIndex = 0;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {

            Application aplic = new Application
            {
                IDUser = AppSession.CurrentUser.ID,
                IDMaster = idmas,
                Description = text.Text,
                PepQuantity = Convert.ToInt32(pep.Text),
                IDService = selectService.ID,
                IDPay = idpay,
                IDDayTime = idtime,
                IDStatus = 1,
                Data = Calendar.SelectedDate,
            };
            Core.Context.Application.Add(aplic);
            Core.Context.SaveChanges();
            MessageBox.Show($"Ваша заявка отправлена! Для её подтверждения вашей заявки вам позвонят по номеру {AppSession.CurrentUser.Phone}! Если номер указан неверно, измените его на странице аккаунта.");
            NavigationService.Navigate(new StartPage());
        }

        private void master_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedMaster = master.SelectedItem as User;
            idmas = selectedMaster.ID;
        }

        private void time_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedTime = time.SelectedItem as DayTime;
            idtime = selectedTime.ID;
        }

        private void pay_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedPay = pay.SelectedItem as Pay;
            idpay = selectedPay.ID;
        }
    };
}
