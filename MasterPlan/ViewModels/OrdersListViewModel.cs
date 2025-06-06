using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterPlan.ViewModels
{
    class OrdersListViewModel
    {
        private ObservableCollection<Models.Order> ordersList;
        public ObservableCollection<OrderCardViewModel> OrdersCardList { get; }
        public OrdersListViewModel()
        {
            Infrastructure.Services.EFDataService eFDataService = new Infrastructure.Services.EFDataService();
            ordersList = eFDataService.GetOrders();
            OrdersCardList = new ObservableCollection<OrderCardViewModel>();
            OrdersCardList = LoadOrders();
        }
        private ObservableCollection<OrderCardViewModel> LoadOrders()
        {
            ObservableCollection<OrderCardViewModel> orders = new ObservableCollection<OrderCardViewModel>();
            foreach(Models.Order order in ordersList)
            {
                OrderCardViewModel orderCardViewModel = new OrderCardViewModel(order);
                orders.Add(orderCardViewModel);
            }
            return new ObservableCollection<OrderCardViewModel>(orders.OrderBy(o => o.Date).OrderBy(o => o.OrderStatus.ID));
        }
    }
}
