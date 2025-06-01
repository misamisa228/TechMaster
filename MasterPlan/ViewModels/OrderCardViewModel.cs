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
        private Models.Client client { get; set; }
        public string SurnameNInitials
        {
            get
            {
                string initials = client.Person.FirstName.First()+"."+ client.Person.Patronymic.First()+".";
                return client.Person.Surname + " " + initials;
            }
        }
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
            FrameNavigationService.NavigationService.Navigate(new OrderInfoPg(new OrderInfoPgViewModel(order)));
        }
        public OrderCardViewModel(Models.Order order)
        {
            this.order = order;
            this.client = order.Client;
            OpenOrderInfoPg = new RelatedCommand(OnOpenOrderInfoPgCommandExecuted);
        }
    }
}
