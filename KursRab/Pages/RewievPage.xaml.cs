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
using System.Xml.Linq;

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
        }
    }
}
