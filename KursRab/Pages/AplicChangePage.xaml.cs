using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace KursRab.Pages
{
    /// <summary>
    /// Логика взаимодействия для AplicChangePage.xaml
    /// </summary>
    public partial class AplicChangePage : Page
    {
        public int idmas;
        public int idtime;
        public int idpay;
        public int idstatus;
        int a;
        public DateTime data;
        public Application aplic { get; set; }
        private Application selectAplic;
        List<User> masters = Core.Context.User.Where(m => m.IDRole == 2).ToList();
        List<Pay> pays = Core.Context.Pay.ToList();
        List<DayTime> days = Core.Context.DayTime.ToList();
        List<Status> stat = Core.Context.Status.ToList();
        public AplicChangePage(Application a)
        {
            InitializeComponent();
            selectAplic = a;
            aplic = a;
            this.DataContext = this;
            name.Text = aplic.User1.Name;

            master.ItemsSource = masters;
            master.DisplayMemberPath = "Name";
            master.SelectedIndex = aplic.IDMaster - 15;

            text.Text = aplic.Description;
            pep.Text = aplic.PepQuantity.ToString();
            if (aplic.IDService == 1)
            {
                pep.Text = "1";
                pep.IsReadOnly = true;
            }
            else if (aplic.IDService == 4)
            {
                pep.Text = "2";
                pep.IsReadOnly = true;
            }
            service.Text = aplic.Service.Name;

            pay.ItemsSource = pays;
            pay.DisplayMemberPath = "Name";
            pay.SelectedIndex = aplic.IDPay - 1;

            time.ItemsSource = days;
            time.DisplayMemberPath = "Name";
            time.SelectedIndex = aplic.IDDayTime - 1;

            Calendar.SelectedDate = aplic.Data;

            status.ItemsSource = stat;
            status.DisplayMemberPath = "Name";
            status.SelectedIndex = aplic.IDStatus - 1;
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if ( string.IsNullOrWhiteSpace(text.Text) || string.IsNullOrWhiteSpace(pep.Text))
            {
                MessageBox.Show("Не все поля заполнены!");
            }
            else if (text.Text != aplic.Description)
            {
                aplic.Description = text.Text;
                Core.Context.SaveChanges();
            }
            else if (idpay != aplic.IDPay)
            {
                aplic.IDPay = idpay;
                Core.Context.SaveChanges();
            }
            else if (idtime != aplic.IDDayTime)
            {
                aplic.IDDayTime = idtime;
                Core.Context.SaveChanges();
            }
            else if (data != aplic.Data)
            {
                aplic.Data = data;
                Core.Context.SaveChanges();
            }
            else if (idstatus != aplic.IDStatus)
            {
                aplic.IDStatus = idstatus;
                Core.Context.SaveChanges();
            }
            else if (!int.TryParse(pep.Text, out a))
            {
                MessageBox.Show("Введите количество людей числом, а не буквами!");
            }
            else if (int.TryParse(pep.Text, out a))
            {
                if (a != aplic.PepQuantity)
                {
                    aplic.PepQuantity = a;
                    Core.Context.SaveChanges();
                }
            }

                NavigationService.Navigate(new AdminPage());
        }
        private void Calendar_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedData = Calendar.SelectedDate;
            data = selectedData.Value;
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

        private void status_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedStatus = status.SelectedItem as Status;
            idstatus = selectedStatus.ID;
        }
    }
}
