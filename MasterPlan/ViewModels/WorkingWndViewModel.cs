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
using System.Windows.Navigation;

namespace MasterPlan.ViewModels
{
    public class WorkingWndViewModel : BaseViewModel
    {
        private string _workingWndTitle = "Список заказов";
        private FrameNavigationService _frameNavigationService;
        private OrdersListPg _ordersListPg;
        private MastersListPg _mastersListPg;
        public string WorkingWndTitle
        {
            get { return _workingWndTitle; }
            set { Set(ref _workingWndTitle, value);}
        }
        private MastersListPg MastersListPg { get; set; }
        private OrdersListPg OrdersListPg { get; set; }
        
        public RelatedCommand OpenMastersListPgCommand { get; }
        public RelatedCommand OpenOrdersListPgCommand { get; }


        private void OnOpenMastersListPgCommandExecuted(object p)
        {
            if (_frameNavigationService.GetContent() == _mastersListPg)
                return;

            _frameNavigationService.NavigateTo(_mastersListPg);
            WorkingWndTitle = "Список мастеров";
        }
        private void OnOpenOrdersListPgCommandExecuted(object p)
        {
            if (_frameNavigationService.GetContent() == _ordersListPg)
                return;

            _frameNavigationService.NavigateTo(_ordersListPg);
            WorkingWndTitle = "Список заказов";
        }

        public WorkingWndViewModel(FrameNavigationService frameNavigationService,OrdersListPg ordersListPg,MastersListPg mastersListPg)
        {
            _frameNavigationService = frameNavigationService;
            _ordersListPg = ordersListPg;
            _mastersListPg = mastersListPg;

            OpenMastersListPgCommand = new RelatedCommand(OnOpenMastersListPgCommandExecuted);
            OpenOrdersListPgCommand = new RelatedCommand(OnOpenOrdersListPgCommandExecuted);
        }
    }
}
