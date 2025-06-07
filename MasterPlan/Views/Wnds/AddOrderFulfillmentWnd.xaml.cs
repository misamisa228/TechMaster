using MasterPlan.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MasterPlan.Views.Wnds
{
    /// <summary>
    /// Логика взаимодействия для AddOrderFulfillmentWnd.xaml
    /// </summary>
    public partial class AddOrderFulfillmentWnd : Window
    {
        internal AddOrderFulfillmentWnd(ScheludeViewModel scheludeViewModel, Models.Order order, ViewModels.MasterCardViewModel masterCardViewModel, DateTime selectedDate)
        {
            InitializeComponent();
            DataContext = new ViewModels.AddOrderFulfillmentWndViewModel(scheludeViewModel, this, order, masterCardViewModel, selectedDate);
        }
    }
}
