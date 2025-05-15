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
using System.Windows.Shapes;

namespace MasterPlan.View.Wnds
{
    /// <summary>
    /// Логика взаимодействия для WorkingWnd.xaml
    /// </summary>
    public partial class WorkingWnd : Window
    {
        public WorkingWnd()
        {
            InitializeComponent();
            WorkingSpace.Navigate(new Pgs.OrdersListPg());
            Infrastructure.Services.FrameNavigationService.NavigationService = WorkingSpace.NavigationService;
        }
    }
}
