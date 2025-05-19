using MasterPlan.Infrastructure.Commands;
using MasterPlan.Infrastructure.Services;
using MasterPlan.View.Pgs;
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
        private View.Pgs.MastersListPg mastersListPg { get; set; }
        private View.Pgs.OrdersListPg ordersListPg { get; set; }
        
        public RelatedCommand OpenMastersListPgCommand { get; }
        public RelatedCommand OpenOrdersListPgCommand { get; }


        private void OnOpenMastersListPgCommandExecuted(object p)
        {
            if (mastersListPg == null)
                mastersListPg = new View.Pgs.MastersListPg();
            if (FrameNavigationService.NavigationService.Content == mastersListPg)
                return;
            FrameNavigationService.NavigationService.Navigate(mastersListPg);
            WorkingWndTitle = "Список мастеров";
        }
        private void OnOpenOrdersListPgCommandExecuted(object p)
        {
            if (ordersListPg == null)
                ordersListPg = new View.Pgs.OrdersListPg();
            if (FrameNavigationService.NavigationService.Content == ordersListPg)
                return;

            FrameNavigationService.NavigationService.Navigate(ordersListPg);
            WorkingWndTitle = "Список заказов";
        }

        public WorkingWndViewModel()
        {
            FrameNavigationService.NavigationService.Navigate(new OrdersListPg());
            OpenMastersListPgCommand = new RelatedCommand(OnOpenMastersListPgCommandExecuted);
            OpenOrdersListPgCommand = new RelatedCommand(OnOpenOrdersListPgCommandExecuted);
        }
    }
}
