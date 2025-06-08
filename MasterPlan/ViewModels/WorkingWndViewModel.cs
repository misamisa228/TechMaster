using MasterPlan.Infrastructure.Commands;
using MasterPlan.Infrastructure.Services;
using MasterPlan.Models;
using MasterPlan.ViewModels.Base;
using MasterPlan.Views.Pgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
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
        private OrdersListPg OrdersListPg { get; set; }
        private ScheludePg TimetablePg { get; set; }

        public RelatedCommand OpenOrdersListPgCommand { get; }
        public RelatedCommand OpenTimetablePgCommand { get; }

        private void OnOpenOrdersListPgCommandExecuted(object p)
        {
                OrdersListPg = new OrdersListPg();
            if (FrameNavigationService.Frame.Content == OrdersListPg)
                return;

            FrameNavigationService.NavigateTo(OrdersListPg);
        }
        private void OnOpenTimetablePgCommandExecuted(object p)
        {
                TimetablePg = new ScheludePg();
            if (FrameNavigationService.Frame.Content == TimetablePg)
                return;

            FrameNavigationService.NavigateTo(TimetablePg);
        }

        public WorkingWndViewModel()
        {
            Manager.workingWnd = this;
            FrameNavigationService.Frame.Navigate(new OrdersListPg());
            OpenOrdersListPgCommand = new RelatedCommand(OnOpenOrdersListPgCommandExecuted);
            OpenTimetablePgCommand = new RelatedCommand(OnOpenTimetablePgCommandExecuted);
        }
    }
}
