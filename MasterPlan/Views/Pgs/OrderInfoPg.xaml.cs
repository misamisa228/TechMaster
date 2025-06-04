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

namespace MasterPlan.Views.Pgs
{
    /// <summary>
    /// Логика взаимодействия для OrderInfoPg.xaml
    /// </summary>
    public partial class OrderInfoPg : Page
    {
        internal OrderInfoPg(ViewModels.OrderInfoPgViewModel orderInfoPgViewModel)
        {
            InitializeComponent();
            DataContext = orderInfoPgViewModel;
        }
    }
}
