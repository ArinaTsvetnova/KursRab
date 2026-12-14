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
using static System.Net.Mime.MediaTypeNames;

namespace KursRab.Pages
{
    /// <summary>
    /// Логика взаимодействия для NewWorkDayPage.xaml
    /// </summary>
    public partial class NewWorkDayPage : Page
    {
        public int idtime;
        public NewWorkDayPage()
        {
            InitializeComponent();
            name.Text = AppSession.CurrentUser.Name;
            List<DayTime> t = Core.Context.DayTime.ToList();
            time.ItemsSource = t;
            time.DisplayMemberPath = "Name";
            time.SelectedIndex = 0;
            DateTime startDate = new DateTime(2026, 1, 1);
            DateTime endDate = DateTime.Today;
            Calendar.BlackoutDates.Add(new CalendarDateRange(startDate, endDate));
        }
        private void time_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedTime = time.SelectedItem as DayTime;
            idtime = selectedTime.ID;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            WorkDay wd = new WorkDay
            {
                IDUser = AppSession.CurrentUser.ID,
                IDDayTime = idtime,
                Data = Calendar.SelectedDate,
            };
            Core.Context.WorkDay.Add(wd);
            Core.Context.SaveChanges();
            MessageBox.Show($"Новое рабочее время установлено!");
            NavigationService.Navigate(new MasterPage());
        }
    }
}
