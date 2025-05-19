using MasterPlan.Infrastructure.Commands;
using MasterPlan.Infrastructure.Services;
using MasterPlan.View.Pgs;
using MasterPlan.View.Wnds;
using MasterPlan.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Navigation;

namespace MasterPlan.ViewModels
{
    internal class OrderCardViewModel : BaseViewModel
    {
        public RelatedCommand OpenOrderInfoPg { get; }

        private void OnOpenOrderInfoPgCommandExecuted(object p)
        {
            FrameNavigationService.NavigationService.Navigate(new OrderInfoPg());
        }
        public OrderCardViewModel()
        {
            OpenOrderInfoPg = new RelatedCommand(OnOpenOrderInfoPgCommandExecuted);
        }
    }
}
