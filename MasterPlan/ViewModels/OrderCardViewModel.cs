using MasterPlan.Infrastructure.Commands;
using MasterPlan.Infrastructure.Services;
using MasterPlan.Views.Pgs;
using MasterPlan.Views.Wnds;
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
        private Models.OrderStatus orderStatus { get; set; }
        public string SurnameNInitials
        {
            get
            {
                string initials = client.Person.FirstName.First()+"."+ client.Person.Patronymic.First()+".";
                return client.Person.Surname + " " + initials;
            }
        }
        public Models.Order Order => order;
        public int OrderNumber => order.ID;
        public DateTime Date => order.Date;
        public string ApplianceCategories  => order.ApplianceCategory.Name;
        public Models.OrderStatus OrderStatus => orderStatus;

        public RelatedCommand OpenOrderInfoPg { get; }

        private void OnOpenOrderInfoPgCommandExecuted(object p)
        {
            FrameNavigationService.NavigationService.Navigate(new OrderInfoPg(new OrderInfoPgViewModel(order)));
        }
        public OrderCardViewModel(Models.Order order)
        {
            this.order = order;
            client = order.Client;
            Models.CalculationOrderStatus calculationOrderStatus = new Models.CalculationOrderStatus(order.OrderFulfillment.FirstOrDefault());
            orderStatus = calculationOrderStatus.OrderStatus;
            OpenOrderInfoPg = new RelatedCommand(OnOpenOrderInfoPgCommandExecuted);
        }
    }
}
