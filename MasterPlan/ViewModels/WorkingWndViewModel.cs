using MasterPlan.Infrastructure.Commands;
using MasterPlan.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MasterPlan.ViewModels
{
    internal class WorkingWndViewModel : BaseViewModel
    {
        private string _workingWndTitle = "Список заказов";
        public string WorkingWndTitle
        {
            get { return _workingWndTitle; }
            set { Set(ref _workingWndTitle, value);}
        }

        public RelatedCommand OpenMastersListPgCommand { get; }
        public RelatedCommand OpenOrdersListPgCommand { get; }


        private void OnOpenMastersListPgCommandExecuted(object p)
        {
            Infrastructure.Services.FrameNavigationService.NavigationService.Navigate(new View.Pgs.MastersListPg());
        }
        private void OnOpenOrdersListPgCommandExecuted(object p)
        {
            Infrastructure.Services.FrameNavigationService.NavigationService.Navigate(new View.Pgs.OrdersListPg());
        }

        public WorkingWndViewModel()
        {
            OpenMastersListPgCommand = new RelatedCommand(OnOpenMastersListPgCommandExecuted);
            OpenOrdersListPgCommand = new RelatedCommand(OnOpenOrdersListPgCommandExecuted);
        }
    }
}
