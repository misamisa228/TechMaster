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
using TechMaster.Models;

namespace TechMaster.Views.Wnds
{
    /// <summary>
    /// Логика взаимодействия для WorkingWnd.xaml
    /// </summary>
    public partial class WorkingWnd : Window
    {
        public WorkingWnd(Employee manager)
        {
            InitializeComponent();
            Infrastructure.Services.FrameNavigationService.Frame = WorkingSpace;
            DataContext = new ViewModels.WorkingWndViewModel(manager, this);
        }
    }
}
