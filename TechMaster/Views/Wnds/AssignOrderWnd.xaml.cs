using TechMaster.ViewModels;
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

namespace TechMaster.Views.Wnds
{
    /// <summary>
    /// Логика взаимодействия для AssignOrderWnd.xaml
    /// </summary>
    public partial class AssignOrderWnd : Window
    {
        internal AssignOrderWnd(EmploymentManagementViewModel scheludeViewModel, Models.Order order, ViewModels.MasterViewModel masterCardViewModel, DateTime selectedDate)
        {
            InitializeComponent();
            DataContext = new ViewModels.AssignOrderWndViewModel(scheludeViewModel, this, order, masterCardViewModel, selectedDate);
        }
    }
}
