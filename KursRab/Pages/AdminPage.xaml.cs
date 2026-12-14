using KursRab.Models;
using System;
using System.Collections.Generic;
using System.Data.Common;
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
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();
            name.Text = AppSession.CurrentUser.Name;
            Load();
        }

        private void Load()
        {
            Client.ItemsSource = null;
            Master.ItemsSource = null;
            Aplic.ItemsSource = null;
            work.ItemsSource = null;
            Serv.ItemsSource = null;
            Client.ItemsSource = Core.Context.User.Where(u => u.IDRole == 3).ToList();
            Master.ItemsSource = Core.Context.User.Where(u => u.IDRole == 2).ToList();
            Aplic.ItemsSource = Core.Context.Application.OrderBy(r => r.Data).ToList();
            work.ItemsSource = Core.Context.WorkDay.OrderBy(r => r.Data).ToList();
            Serv.ItemsSource = Core.Context.Service.ToList();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                AppSession.CurrentUser = null;
                UserInfo.user = null;
                NavigationService.Navigate(new StartPage());
            }
        }

        private void Delite_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите удалить этого клиента?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Button button = sender as Button;

                var usserr = button.DataContext as User;

                if (usserr != null)
                {
                    int userId = usserr.ID;
                }
                var applications = Core.Context.Application.Where(a => a.IDUser == usserr.ID).ToList();
                Core.Context.Application.RemoveRange(applications);

                var reviews = Core.Context.Review.Where(a => a.IDUser == usserr.ID).ToList();
                Core.Context.Review.RemoveRange(reviews);

                var userr = Core.Context.User.Where(a => a.ID == usserr.ID).ToList();
                Core.Context.User.RemoveRange(userr);

                var user = Core.Context.User.Find(usserr.ID);
                if (user != null)
                {
                    Core.Context.User.Remove(user);
                }

                Core.Context.SaveChanges();
                Load();
                MessageBox.Show("Пользователь успешно удалён!");
            }    
        }

        private void DeliteM_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите удалить этого пользователя?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Button button = sender as Button;

                var masterr = button.DataContext as User;

                if (masterr != null)
                {
                    int userId = masterr.ID;
                }
                var workday = Core.Context.WorkDay.Where(a => a.IDUser == masterr.ID).ToList();
                Core.Context.WorkDay.RemoveRange(workday);

                var userser = Core.Context.UserService.Where(a => a.IDUser == masterr.ID).ToList();
                Core.Context.UserService.RemoveRange(userser);

                var applications = Core.Context.Application.Where(a => a.IDMaster == masterr.ID).ToList();
                Core.Context.Application.RemoveRange(applications);

                var userr = Core.Context.User.Where(a => a.ID == masterr.ID).ToList();
                Core.Context.User.RemoveRange(userr);

                var user = Core.Context.User.Find(masterr.ID);
                if (user != null)
                {
                    Core.Context.User.Remove(user);
                }

                Core.Context.SaveChanges();
                Load();
                MessageBox.Show("Пользователь успешно удалён!");
            }
        }

        private void StatChange_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Application selectAplic = btn.DataContext as Application;
            if (selectAplic == null)
            {
                MessageBox.Show("Заявка недоступна, попробуйте зайти позднее");
            }
            else
            {
                NavigationService.Navigate(new AplicChangePage(selectAplic));
            }
        }

        private void Otchot_Click(object sender, RoutedEventArgs e)
        {
            var allUsers = Core.Context.User.Where(u => u.IDRole == 3).ToList();
            var allApplications = Core.Context.Application.ToList();
            var allServices = Core.Context.Service.ToList();

            var application = new Microsoft.Office.Interop.Word.Application();
            Microsoft.Office.Interop.Word.Document document = application.Documents.Add();

            foreach (var user in allUsers)
            {
                Microsoft.Office.Interop.Word.Paragraph userParagraph = document.Paragraphs.Add();
                Microsoft.Office.Interop.Word.Range userRange = userParagraph.Range;
                userRange.Text = user.Name;
                userParagraph.set_Style("Заголовок 1");
                userRange.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphCenter;
                userRange.InsertParagraphAfter();
                document.Paragraphs.Add();

                var userApplications = allApplications
                .Where(a => a.IDUser == user.ID).ToList();

                Microsoft.Office.Interop.Word.Paragraph tableParagraph = document.Paragraphs.Add();
                Microsoft.Office.Interop.Word.Range tableRange = tableParagraph.Range;
                Microsoft.Office.Interop.Word.Table servicesTable = document.Tables.Add(tableRange, userApplications.Count + 1, 2);
                servicesTable.Borders.InsideLineStyle = servicesTable.Borders.OutsideLineStyle = Microsoft.Office.Interop.Word.WdLineStyle.wdLineStyleSingle;
                servicesTable.Range.Cells.VerticalAlignment = Microsoft.Office.Interop.Word.WdCellVerticalAlignment.wdCellAlignVerticalCenter;

                Microsoft.Office.Interop.Word.Range cellRange;

                cellRange = servicesTable.Cell(1, 1).Range;
                cellRange.Text = "Услуга";
                cellRange = servicesTable.Cell(1, 2).Range;
                cellRange.Text = "Сумма";

                servicesTable.Rows[1].Range.Font.Name = "Times New Roman";
                servicesTable.Rows[1].Range.Font.Size = 14;
                servicesTable.Rows[1].Range.Bold = 1;
                servicesTable.Rows[1].Range.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphCenter;

                for (int i = 0; i < userApplications.Count; i++)
                {
                    var currentApplication = userApplications[i];
                    var service = allServices.FirstOrDefault(s => s.ID == currentApplication.IDService);

                    cellRange = servicesTable.Cell(i + 2, 1).Range;
                    cellRange.Text = service != null ? service.Name : "Неизвестная услуга";
                    cellRange.Font.Name = "Times New Roman";
                    cellRange.Font.Size = 12;

                    cellRange = servicesTable.Cell(i + 2, 2).Range;
                    cellRange.Text = currentApplication.Service.Price.ToString("N2") + " руб.";
                    cellRange.Font.Name = "Times New Roman";
                    cellRange.Font.Size = 12;
                }


                document.Paragraphs.Add();

                decimal totalSum = userApplications.Sum(a => a.Service.Price);
                Microsoft.Office.Interop.Word.Paragraph totalParagraph = document.Paragraphs.Add();
                Microsoft.Office.Interop.Word.Range totalRange = totalParagraph.Range;
                totalRange.Text = $"Итого к оплате: {totalSum.ToString("N2")} руб.";
                totalParagraph.set_Style("Подзаголовок");
                totalRange.Font.Color = Microsoft.Office.Interop.Word.WdColor.wdColorDarkBlue;
                totalRange.InsertParagraphAfter();

                document.Paragraphs.Add();

                if (user != allUsers.LastOrDefault())
                    document.Words.Last.InsertBreak(Microsoft.Office.Interop.Word.WdBreakType.wdPageBreak);
            }

            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            document.SaveAs2($@"{desktop}\Отчет по гончарной мастерской.docx");
            document.SaveAs2($@"{desktop}\Отчет по гончарной мастерской.pdf",
            Microsoft.Office.Interop.Word.WdExportFormat.wdExportFormatPDF);

            foreach (Microsoft.Office.Interop.Word.Section section in document.Sections)
            {
                Microsoft.Office.Interop.Word.HeaderFooter footer = section.Footers[Microsoft.Office.Interop.Word.WdHeaderFooterIndex.wdHeaderFooterPrimary];
                footer.PageNumbers.Add(Microsoft.Office.Interop.Word.WdPageNumberAlignment.wdAlignPageNumberCenter);
            }

            document.ActiveWindow.ActivePane.View.SeekView = Microsoft.Office.Interop.Word.WdSeekView.wdSeekCurrentPageFooter;

            Object oMissing = System.Reflection.Missing.Value;
            Object TotalPages = Microsoft.Office.Interop.Word.WdFieldType.wdFieldNumPages;
            Object CurrentPage = Microsoft.Office.Interop.Word.WdFieldType.wdFieldPage;

            document.ActiveWindow.Selection.Fields.Add(
            document.ActiveWindow.Selection.Range,
            ref CurrentPage, ref oMissing, ref oMissing);
            document.ActiveWindow.Selection.TypeText(" из ");
            document.ActiveWindow.Selection.Fields.Add(
            document.ActiveWindow.Selection.Range,
            ref TotalPages, ref oMissing, ref oMissing);

            foreach (Microsoft.Office.Interop.Word.Section section in document.Sections)
            {
                Microsoft.Office.Interop.Word.Range headerRange = section.Headers[Microsoft.Office.Interop.Word.WdHeaderFooterIndex.wdHeaderFooterPrimary].Range;
                headerRange.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphCenter;
                headerRange.Font.ColorIndex = Microsoft.Office.Interop.Word.WdColorIndex.wdBlack;
                headerRange.Font.Size = 10;
                headerRange.Text = DateTime.Now.ToString("dd/MM/yyyy");
            }

            document.Close();
            application.Quit();
        }

        private void Redact_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            User selectUser = btn.DataContext as User;
            if (selectUser == null)
            {
                MessageBox.Show("Книга недоступна, попробуйте зайти позднее");
            }
            NavigationService.Navigate(new ClientRedactPage(selectUser));
        }

        private void RedactM_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            User selectUser = btn.DataContext as User;
            if (selectUser == null)
            {
                MessageBox.Show("Книга недоступна, попробуйте зайти позднее");
            }
            NavigationService.Navigate(new MasterRedactPage(selectUser));
        }

        private void NewServ_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ServicePage());
        }

        private void Red_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Del_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите удалить эту услугу?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Button button = sender as Button;
                var ser = button.DataContext as Service;

                var applications = Core.Context.Application.Where(a => a.IDService == ser.ID).ToList();
                Core.Context.Application.RemoveRange(applications);

                var reviews = Core.Context.Review.Where(a => a.IDService == ser.ID).ToList();
                Core.Context.Review.RemoveRange(reviews);

                var usservic = Core.Context.UserService.Where(a => a.IDService == ser.ID).ToList();
                Core.Context.UserService.RemoveRange(usservic);

                var fav = Core.Context.Favorites.Where(a => a.IDService == ser.ID).ToList();
                Core.Context.Favorites.RemoveRange(fav);

                var serv = Core.Context.Service.Find(ser.ID);
                if (serv != null)
                {
                    Core.Context.Service.Remove(serv);
                }
                Core.Context.SaveChanges();
                Load();
                MessageBox.Show("Услуга успешно удалена!");
            }
        }
    }
}
