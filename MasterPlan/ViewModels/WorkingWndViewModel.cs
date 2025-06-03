using MasterPlan.Infrastructure.Commands;
using MasterPlan.Infrastructure.Services;
using MasterPlan.View.Pgs;
using MasterPlan.ViewModels.Base;
using MasterPlan.Views.Pgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Navigation;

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
        private MastersListPg MastersListPg { get; set; }
        private OrdersListPg OrdersListPg { get; set; }
        private TimetablePg TimetablePg { get; set; }

        public RelatedCommand OpenMastersListPgCommand { get; }
        public RelatedCommand OpenOrdersListPgCommand { get; }
        public RelatedCommand OpenTimetablePgCommand { get; }

        private void OnOpenMastersListPgCommandExecuted(object p)
        {
            if (MastersListPg == null)
                MastersListPg = new MastersListPg();
            if (FrameNavigationService.NavigationService.Content == MastersListPg)
                return;
            FrameNavigationService.NavigationService.Navigate(MastersListPg);
            WorkingWndTitle = "Список мастеров";
        }
        private void OnOpenOrdersListPgCommandExecuted(object p)
        {
            if (OrdersListPg == null)
                OrdersListPg = new OrdersListPg();
            if (FrameNavigationService.NavigationService.Content == OrdersListPg)
                return;

            FrameNavigationService.NavigationService.Navigate(OrdersListPg);
            WorkingWndTitle = "Список заказов";
        }
        private void OnOpenTimetablePgCommandExecuted(object p)
        {
            if (TimetablePg == null)
                TimetablePg = new TimetablePg();
            if (FrameNavigationService.NavigationService.Content == TimetablePg)
                return;

            FrameNavigationService.NavigationService.Navigate(TimetablePg);
            WorkingWndTitle = "Расписание";
        }

        public WorkingWndViewModel()
        {
            FrameNavigationService.NavigationService.Navigate(new OrdersListPg());
            OpenMastersListPgCommand = new RelatedCommand(OnOpenMastersListPgCommandExecuted);
            OpenOrdersListPgCommand = new RelatedCommand(OnOpenOrdersListPgCommandExecuted);
            OpenTimetablePgCommand = new RelatedCommand(OnOpenTimetablePgCommandExecuted);
        }
    }
}
