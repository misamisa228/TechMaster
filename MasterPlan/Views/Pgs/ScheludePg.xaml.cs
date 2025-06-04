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
    /// Логика взаимодействия для ScheludePg.xaml
    /// </summary>
    public partial class ScheludePg : Page
    {
        public ScheludePg()
        {
            InitializeComponent();
            DataContext = new ViewModels.ScheludeViewModel();
        }
    }
}
