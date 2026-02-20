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

namespace TechMaster.Views.Wnds
{
    /// <summary>
    /// Логика взаимодействия для AuthorizationWnd.xaml
    /// </summary>
    public partial class AuthorizationWnd : Window
    {
        public AuthorizationWnd()
        {
            InitializeComponent();
            DataContext = new ViewModels.AuthorizationWndViewModel(this);
        }

        private void Passwd_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is ViewModels.AuthorizationWndViewModel viewModel)
            {
                viewModel.Password = ((PasswordBox)sender).Password;
            }
        }
    }
}
