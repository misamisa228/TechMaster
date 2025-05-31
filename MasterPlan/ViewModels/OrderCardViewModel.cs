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
        private Models.Order order { get; set; }
        public string ClientFullName => order.Client.Person.FullName;
        public int OrderNumber => order.ID;
        public DateTime Date => order.Date;
        public string ApplianceCategories  => order.ApplianceCategory.Name;
        public Models.OrderStatus OrderStatus => order.OrderFulfillment
            .Where(of => of.OrderID == OrderNumber)
            .OrderByDescending(of => of.Time)
            .Select(of => of.OrderStatus)
            .First();

        public RelatedCommand OpenOrderInfoPg { get; }

        private void OnOpenOrderInfoPgCommandExecuted(object p)
        {
            FrameNavigationService.NavigationService.Navigate(new OrderInfoPg());
        }
        public OrderCardViewModel(Models.Order order)
        {
            this.order = order;
            OpenOrderInfoPg = new RelatedCommand(OnOpenOrderInfoPgCommandExecuted);
        }
    }
}
