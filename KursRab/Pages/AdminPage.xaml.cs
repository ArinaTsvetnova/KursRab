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
        public int idmas;
        List<User> masters = Core.Context.User.Where(m => m.IDRole == 2).ToList();
        public AdminPage()
        {
            InitializeComponent();
            name.Text = AppSession.CurrentUser.Name;
            mast.ItemsSource = masters;
            mast.DisplayMemberPath = "Name";
            mast.SelectedIndex = 0;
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
            // 1. Получаем только клиентов (роль 3)
            var allUsers = Core.Context.User.Where(u => u.IDRole == 3).ToList();

            // 2. Получаем ТОЛЬКО выполненные заявки (IDStatus == 4)
            // Важно: если у вас есть навигационное свойство Service в Application, 
            // лучше добавить .Include(a => a.Service), чтобы цена загрузилась сразу.
            var allApplications = Core.Context.Application
                .Where(a => a.IDStatus == 4)
                .ToList();

            var allServices = Core.Context.Service.ToList();

            var application = new Microsoft.Office.Interop.Word.Application();
            Microsoft.Office.Interop.Word.Document document = application.Documents.Add();

            foreach (var user in allUsers)
            {
                // Фильтруем заявки конкретного пользователя из уже отфильтрованного списка (только статус 4)
                var userApplications = allApplications
                    .Where(a => a.IDUser == user.ID)
                    .ToList();

                // Если у клиента нет выполненных заявок, пропускаем его, чтобы не создавать пустой лист
                if (userApplications.Count == 0) continue;

                // --- Заголовок с именем клиента ---
                Microsoft.Office.Interop.Word.Paragraph userParagraph = document.Paragraphs.Add();
                Microsoft.Office.Interop.Word.Range userRange = userParagraph.Range;
                userRange.Text = user.Name;
                userParagraph.set_Style("Заголовок 1");
                userRange.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphCenter;
                userRange.InsertParagraphAfter();
                document.Paragraphs.Add();

                // --- Создание таблицы ---
                Microsoft.Office.Interop.Word.Paragraph tableParagraph = document.Paragraphs.Add();
                Microsoft.Office.Interop.Word.Range tableRange = tableParagraph.Range;

                // +1 строка для шапки таблицы
                Microsoft.Office.Interop.Word.Table servicesTable = document.Tables.Add(tableRange, userApplications.Count + 1, 2);
                servicesTable.Borders.InsideLineStyle = servicesTable.Borders.OutsideLineStyle = Microsoft.Office.Interop.Word.WdLineStyle.wdLineStyleSingle;
                servicesTable.Range.Cells.VerticalAlignment = Microsoft.Office.Interop.Word.WdCellVerticalAlignment.wdCellAlignVerticalCenter;

                Microsoft.Office.Interop.Word.Range cellRange;

                // Шапка таблицы
                cellRange = servicesTable.Cell(1, 1).Range;
                cellRange.Text = "Услуга";
                cellRange = servicesTable.Cell(1, 2).Range;
                cellRange.Text = "Сумма";

                servicesTable.Rows[1].Range.Font.Name = "Times New Roman";
                servicesTable.Rows[1].Range.Font.Size = 14;
                servicesTable.Rows[1].Range.Bold = 1;
                servicesTable.Rows[1].Range.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphCenter;

                decimal totalSum = 0;

                // Заполнение строк таблицы
                for (int i = 0; i < userApplications.Count; i++)
                {
                    var currentApplication = userApplications[i];

                    // Ищем услугу. Используем allServices, так как он загружен отдельно
                    var service = allServices.FirstOrDefault(s => s.ID == currentApplication.IDService);

                    string serviceName = service != null ? service.Name : "Услуга удалена";
                    decimal price = service != null ? service.Price : 0;

                    // Добавляем цену к общей сумме
                    totalSum += price;

                    // Ячейка с названием услуги
                    cellRange = servicesTable.Cell(i + 2, 1).Range;
                    cellRange.Text = serviceName;
                    cellRange.Font.Name = "Times New Roman";
                    cellRange.Font.Size = 12;

                    // Ячейка с ценой
                    cellRange = servicesTable.Cell(i + 2, 2).Range;
                    cellRange.Text = price.ToString("N2") + " руб.";
                    cellRange.Font.Name = "Times New Roman";
                    cellRange.Font.Size = 12;
                }

                document.Paragraphs.Add();

                // --- Итого ---
                Microsoft.Office.Interop.Word.Paragraph totalParagraph = document.Paragraphs.Add();
                Microsoft.Office.Interop.Word.Range totalRange = totalParagraph.Range;
                totalRange.Text = $"Итого принес прибыли: {totalSum.ToString("N2")} руб.";
                totalParagraph.set_Style("Подзаголовок");
                totalRange.Font.Color = Microsoft.Office.Interop.Word.WdColor.wdColorDarkBlue;
                totalRange.InsertParagraphAfter();

                document.Paragraphs.Add();

                // Разрыв страницы, если это не последний пользователь в списке
                // (Проверяем по ссылке на объект, так надежнее чем LastOrDefault при наличии continue)
                if (user != allUsers.Last())
                {
                    // Вставляем разрыв страницы после последнего абзаца
                    object breakPage = Microsoft.Office.Interop.Word.WdBreakType.wdPageBreak;
                    document.Paragraphs.Last.Range.InsertBreak(ref breakPage);
                }
            }

            application.Visible = true;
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
            Button btn = sender as Button;
            Service selectServ = btn.DataContext as Service;
            if (selectServ == null)
            {
                MessageBox.Show("Книга недоступна, попробуйте зайти позднее");
            }
            NavigationService.Navigate(new ServiceRedactPage(selectServ));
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

        private void Ot_Click(object sender, RoutedEventArgs e)
        {
            // 1. Определяем границы текущего месяца
            DateTime now = DateTime.Now;
            DateTime startDate = new DateTime(now.Year, now.Month, 1);
            DateTime endDate = startDate.AddMonths(1).AddDays(-1);

            // 2. Получаем все активные услуги
            var allServices = Core.Context.Service.ToList();

            // 3. Получаем заявки со статусом 4 (Выполнено) за текущий месяц
            var allApplications = Core.Context.Application
                .Where(a => a.IDStatus == 4 &&
                            a.Data >= startDate &&
                            a.Data <= endDate)
                .ToList();

            var application = new Microsoft.Office.Interop.Word.Application();
            Microsoft.Office.Interop.Word.Document document = application.Documents.Add();

            // Заголовок отчета
            Microsoft.Office.Interop.Word.Paragraph titleParagraph = document.Paragraphs.Add();
            titleParagraph.Range.Text = $"Отчет по популярности услуг за {startDate:MMMM yyyy}";
            titleParagraph.set_Style("Заголовок 1");
            titleParagraph.Range.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphCenter;
            titleParagraph.Range.InsertParagraphAfter();
            document.Paragraphs.Add();

            decimal globalTotalSum = 0;

            foreach (var service in allServices)
            {
                // Ищем все заявки, где была заказана именно эта услуга
                var serviceApplications = allApplications
                    .Where(a => a.IDService == service.ID)
                    .ToList();

                // Если услугу никто не заказывал в этом месяце, пропускаем её
                if (serviceApplications.Count == 0) continue;

                // --- Заголовок с названием услуги ---
                Microsoft.Office.Interop.Word.Paragraph serviceParagraph = document.Paragraphs.Add();
                Microsoft.Office.Interop.Word.Range serviceRange = serviceParagraph.Range;
                serviceRange.Text = $"{service.Name} (Цена: {service.Price} руб.)";
                serviceParagraph.set_Style("Заголовок 2");
                serviceRange.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphLeft;
                serviceRange.InsertParagraphAfter();
                document.Paragraphs.Add();

                // --- Создание таблицы ---
                Microsoft.Office.Interop.Word.Paragraph tableParagraph = document.Paragraphs.Add();
                Microsoft.Office.Interop.Word.Range tableRange = tableParagraph.Range;

                // Столбцы: Дата, Клиент, Сумма
                Microsoft.Office.Interop.Word.Table servicesTable = document.Tables.Add(tableRange, serviceApplications.Count + 1, 3);
                servicesTable.Borders.InsideLineStyle = servicesTable.Borders.OutsideLineStyle = Microsoft.Office.Interop.Word.WdLineStyle.wdLineStyleSingle;
                servicesTable.Range.Cells.VerticalAlignment = Microsoft.Office.Interop.Word.WdCellVerticalAlignment.wdCellAlignVerticalCenter;

                Microsoft.Office.Interop.Word.Range cellRange;

                // Шапка таблицы
                cellRange = servicesTable.Cell(1, 1).Range;
                cellRange.Text = "Дата оказания";
                cellRange = servicesTable.Cell(1, 2).Range;
                cellRange.Text = "Клиент";
                cellRange = servicesTable.Cell(1, 3).Range;
                cellRange.Text = "Сумма";

                servicesTable.Rows[1].Range.Font.Name = "Times New Roman";
                servicesTable.Rows[1].Range.Font.Size = 12;
                servicesTable.Rows[1].Range.Bold = 1;
                servicesTable.Rows[1].Range.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphCenter;

                decimal serviceTotalSum = 0;

                // Заполнение строк таблицы
                for (int i = 0; i < serviceApplications.Count; i++)
                {
                    var currentApplication = serviceApplications[i];

                    // Получаем имя клиента
                    var client = Core.Context.User.FirstOrDefault(u => u.ID == currentApplication.IDUser);
                    string clientName = client != null ? client.Name : "Неизвестно";

                    decimal price = service.Price; // Цена берется из самой услуги
                    string dateStr = currentApplication.Data.HasValue
                        ? currentApplication.Data.Value.ToString("dd.MM.yyyy")
                        : "Дата не указана";

                    serviceTotalSum += price;

                    // Ячейка 1: Дата
                    cellRange = servicesTable.Cell(i + 2, 1).Range;
                    cellRange.Text = dateStr;
                    cellRange.Font.Name = "Times New Roman";
                    cellRange.Font.Size = 11;

                    // Ячейка 2: Клиент
                    cellRange = servicesTable.Cell(i + 2, 2).Range;
                    cellRange.Text = clientName;
                    cellRange.Font.Name = "Times New Roman";
                    cellRange.Font.Size = 11;

                    // Ячейка 3: Цена
                    cellRange = servicesTable.Cell(i + 2, 3).Range;
                    cellRange.Text = price.ToString("N2") + " руб.";
                    cellRange.Font.Name = "Times New Roman";
                    cellRange.Font.Size = 11;
                }

                document.Paragraphs.Add();

                // --- Итого по услуге ---
                Microsoft.Office.Interop.Word.Paragraph totalParagraph = document.Paragraphs.Add();
                Microsoft.Office.Interop.Word.Range totalRange = totalParagraph.Range;
                totalRange.Text = $"Всего продано: {serviceApplications.Count} раз. Выручка: {serviceTotalSum.ToString("N2")} руб.";
                totalRange.Font.Bold = 1;
                totalRange.Font.Color = Microsoft.Office.Interop.Word.WdColor.wdColorDarkBlue;
                totalRange.InsertParagraphAfter();

                globalTotalSum += serviceTotalSum;

                document.Paragraphs.Add();

                // Разрыв страницы после каждой услуги, кроме последней
                // Для простоты используем LastOrDefault из списка услуг, у которых есть заявки
                // Но так как мы используем continue, лучше проверить, есть ли еще услуги с заявками

                // Простой вариант разрыва:
                object breakPage = Microsoft.Office.Interop.Word.WdBreakType.wdPageBreak;
                document.Paragraphs.Last.Range.InsertBreak(ref breakPage);
            }

            // Общий итог в конце документа (опционально)
            if (globalTotalSum > 0)
            {
                Microsoft.Office.Interop.Word.Paragraph grandTotalParagraph = document.Paragraphs.Add();
                grandTotalParagraph.Range.Text = $"ОБЩАЯ ВЫРУЧКА СТУДИИ ЗА МЕСЯЦ: {globalTotalSum.ToString("N2")} руб.";
                grandTotalParagraph.set_Style("Заголовок 1");
                grandTotalParagraph.Range.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphCenter;
                grandTotalParagraph.Range.Font.Color = Microsoft.Office.Interop.Word.WdColor.wdColorRed;
            }

            application.Visible = true;
        }

        private void Otch_Click(object sender, RoutedEventArgs e)
        {
            // 1. Определяем границы текущей недели
            DateTime now = DateTime.Now;
            // Находим понедельник текущей недели (DayOfWeek.Monday = 1)
            int diff = now.DayOfWeek - DayOfWeek.Monday;
            if (diff < 0) diff += 7; // Корректировка для воскресенья, если оно считается началом недели в системе

            DateTime startDate = now.AddDays(-diff).Date; // Понедельник 00:00
            DateTime endDate = startDate.AddDays(6).AddHours(23).AddMinutes(59).AddSeconds(59); // Воскресенье 23:59:59

            // 2. Получаем клиентов (роль 3)
            var allUsers = Core.Context.User.Where(u => u.IDRole == 3).ToList();

            // 3. Получаем заявки со статусом 4 за текущую неделю
            var allApplications = Core.Context.Application
                .Where(a => a.IDStatus == 4 &&
                            a.Data >= startDate &&
                            a.Data <= endDate)
                .ToList();

            var allServices = Core.Context.Service.ToList();

            var application = new Microsoft.Office.Interop.Word.Application();
            Microsoft.Office.Interop.Word.Document document = application.Documents.Add();

            // Заголовок отчета
            Microsoft.Office.Interop.Word.Paragraph titleParagraph = document.Paragraphs.Add();
            titleParagraph.Range.Text = $"Отчет о прибыли за неделю ({startDate:dd.MM} - {endDate:dd.MM.yyyy})";
            titleParagraph.set_Style("Заголовок 1");
            titleParagraph.Range.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphCenter;
            titleParagraph.Range.InsertParagraphAfter();
            document.Paragraphs.Add();

            foreach (var user in allUsers)
            {
                var userApplications = allApplications
                    .Where(a => a.IDUser == user.ID)
                    .ToList();

                if (userApplications.Count == 0) continue;

                // --- Имя клиента ---
                Microsoft.Office.Interop.Word.Paragraph userParagraph = document.Paragraphs.Add();
                Microsoft.Office.Interop.Word.Range userRange = userParagraph.Range;
                userRange.Text = user.Name;
                userParagraph.set_Style("Заголовок 2");
                userRange.InsertParagraphAfter();
                document.Paragraphs.Add();

                // --- Таблица ---
                Microsoft.Office.Interop.Word.Paragraph tableParagraph = document.Paragraphs.Add();
                Microsoft.Office.Interop.Word.Range tableRange = tableParagraph.Range;

                Microsoft.Office.Interop.Word.Table servicesTable = document.Tables.Add(tableRange, userApplications.Count + 1, 3);
                servicesTable.Borders.InsideLineStyle = servicesTable.Borders.OutsideLineStyle = Microsoft.Office.Interop.Word.WdLineStyle.wdLineStyleSingle;
                servicesTable.Range.Cells.VerticalAlignment = Microsoft.Office.Interop.Word.WdCellVerticalAlignment.wdCellAlignVerticalCenter;

                Microsoft.Office.Interop.Word.Range cellRange;

                // Шапка
                cellRange = servicesTable.Cell(1, 1).Range;
                cellRange.Text = "Услуга";
                cellRange = servicesTable.Cell(1, 2).Range;
                cellRange.Text = "Дата";
                cellRange = servicesTable.Cell(1, 3).Range;
                cellRange.Text = "Сумма";

                servicesTable.Rows[1].Range.Font.Bold = 1;
                servicesTable.Rows[1].Range.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphCenter;

                decimal totalSum = 0;

                for (int i = 0; i < userApplications.Count; i++)
                {
                    var currentApplication = userApplications[i];
                    var service = allServices.FirstOrDefault(s => s.ID == currentApplication.IDService);

                    string serviceName = service != null ? service.Name : "Услуга удалена";
                    decimal price = service != null ? service.Price : 0;

                    // Форматирование даты (используем исправленный вариант)
                    string dateStr = currentApplication.Data?.ToString("dd.MM.yyyy") ?? "Нет даты";

                    totalSum += price;

                    cellRange = servicesTable.Cell(i + 2, 1).Range;
                    cellRange.Text = serviceName;

                    cellRange = servicesTable.Cell(i + 2, 2).Range;
                    cellRange.Text = dateStr;

                    cellRange = servicesTable.Cell(i + 2, 3).Range;
                    cellRange.Text = price.ToString("N2") + " руб.";
                }

                document.Paragraphs.Add();

                // --- Итого ---
                Microsoft.Office.Interop.Word.Paragraph totalParagraph = document.Paragraphs.Add();
                Microsoft.Office.Interop.Word.Range totalRange = totalParagraph.Range;
                totalRange.Text = $"Итого за неделю: {totalSum.ToString("N2")} руб.";
                totalRange.Font.Bold = 1;
                totalRange.Font.Color = Microsoft.Office.Interop.Word.WdColor.wdColorDarkBlue;
                totalRange.InsertParagraphAfter();

                document.Paragraphs.Add();

                if (user != allUsers.Last())
                {
                    object breakPage = Microsoft.Office.Interop.Word.WdBreakType.wdPageBreak;
                    document.Paragraphs.Last.Range.InsertBreak(ref breakPage);
                }
            }

            application.Visible = true;
        }
        private void GenerateMasterReport_Click(object sender, RoutedEventArgs e)
        {
            if (mast.SelectedItem == null)
            {
                MessageBox.Show("Выберите мастера из списка!");
                return;
            }

            User selectedMaster = mast.SelectedItem as User;
            if (selectedMaster == null) return;

            // 1. Границы текущего месяца
            DateTime now = DateTime.Now;
            DateTime startDate = new DateTime(now.Year, now.Month, 1);
            DateTime endDate = startDate.AddMonths(1).AddDays(-1);

            // 2. Получаем данные
            // Фильтруем: Статус 4 (Выполнено), ID Мастера совпадает, Дата в пределах месяца
            var masterApplications = Core.Context.Application
                .Where(a => a.IDStatus == 4 &&
                            a.IDMaster == selectedMaster.ID &&
                            a.Data >= startDate &&
                            a.Data <= endDate)
                .ToList();

            var allServices = Core.Context.Service.ToList();

            if (masterApplications.Count == 0)
            {
                MessageBox.Show($"У мастера {selectedMaster.Name} нет выполненных заявок за этот месяц.");
                return;
            }

            // 3. Создаем Word документ
            var application = new Microsoft.Office.Interop.Word.Application();
            Microsoft.Office.Interop.Word.Document document = application.Documents.Add();

            // Заголовок
            Microsoft.Office.Interop.Word.Paragraph titleParagraph = document.Paragraphs.Add();
            titleParagraph.Range.Text = $"Отчет по работе мастера: {selectedMaster.Name}";
            titleParagraph.set_Style("Заголовок 1");
            titleParagraph.Range.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphCenter;
            titleParagraph.Range.InsertParagraphAfter();

            Microsoft.Office.Interop.Word.Paragraph periodParagraph = document.Paragraphs.Add();
            periodParagraph.Range.Text = $"Период: {startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy}";
            periodParagraph.Range.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphCenter;
            periodParagraph.Range.Font.Italic = 1;
            periodParagraph.Range.InsertParagraphAfter();
            document.Paragraphs.Add();

            // Таблица
            Microsoft.Office.Interop.Word.Paragraph tableParagraph = document.Paragraphs.Add();
            Microsoft.Office.Interop.Word.Range tableRange = tableParagraph.Range;

            // Столбцы: Услуга, Клиент, Дата, Сумма
            Microsoft.Office.Interop.Word.Table reportTable = document.Tables.Add(tableRange, masterApplications.Count + 1, 4);
            reportTable.Borders.InsideLineStyle = reportTable.Borders.OutsideLineStyle = Microsoft.Office.Interop.Word.WdLineStyle.wdLineStyleSingle;
            reportTable.Range.Cells.VerticalAlignment = Microsoft.Office.Interop.Word.WdCellVerticalAlignment.wdCellAlignVerticalCenter;

            Microsoft.Office.Interop.Word.Range cellRange;

            // Шапка таблицы
            string[] headers = { "Услуга", "Клиент", "Дата", "Сумма" };
            for (int col = 0; col < 4; col++)
            {
                cellRange = reportTable.Cell(1, col + 1).Range;
                cellRange.Text = headers[col];
                cellRange.Font.Bold = 1;
                cellRange.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphCenter;
            }

            decimal totalSum = 0;

            // Заполнение данными
            for (int i = 0; i < masterApplications.Count; i++)
            {
                var app = masterApplications[i];
                var service = allServices.FirstOrDefault(s => s.ID == app.IDService);

                // Получаем имя клиента
                var client = Core.Context.User.FirstOrDefault(u => u.ID == app.IDUser);
                string clientName = client != null ? client.Name : "Неизвестно";

                string serviceName = service != null ? service.Name : "Услуга удалена";
                decimal price = service != null ? service.Price : 0;
                string dateStr = app.Data?.ToString("dd.MM.yyyy") ?? "Нет даты";

                totalSum += price;

                // Запись в ячейки
                reportTable.Cell(i + 2, 1).Range.Text = serviceName;
                reportTable.Cell(i + 2, 2).Range.Text = clientName;
                reportTable.Cell(i + 2, 3).Range.Text = dateStr;
                reportTable.Cell(i + 2, 4).Range.Text = price.ToString("N2") + " руб.";
            }

            document.Paragraphs.Add();

            // Итого
            Microsoft.Office.Interop.Word.Paragraph totalParagraph = document.Paragraphs.Add();
            Microsoft.Office.Interop.Word.Range totalRange = totalParagraph.Range;
            totalRange.Text = $"Общая выручка мастера за месяц: {totalSum.ToString("N2")} руб.";
            totalRange.Font.Bold = 1;
            totalRange.Font.Size = 14;
            totalRange.Font.Color = Microsoft.Office.Interop.Word.WdColor.wdColorDarkBlue;

            application.Visible = true;
        }
        private void master_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedMaster = mast.SelectedItem as User;
            idmas = selectedMaster.ID;
        }
    }
}
