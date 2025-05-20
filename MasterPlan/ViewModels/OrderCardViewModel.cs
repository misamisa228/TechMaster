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
    public class OrderCardViewModel : BaseViewModel
    {
        private FrameNavigationService _frameNavigationService;
        public RelatedCommand OpenOrderInfoPg { get; }

        private void OnOpenOrderInfoPgCommandExecuted(object p)
        {
            _frameNavigationService.NavigateTo(new OrderInfoPg());
        }
        public OrderCardViewModel(FrameNavigationService frameNavigationService)
        {
            _frameNavigationService = frameNavigationService;
            OpenOrderInfoPg = new RelatedCommand(OnOpenOrderInfoPgCommandExecuted);
        }
    }
}
