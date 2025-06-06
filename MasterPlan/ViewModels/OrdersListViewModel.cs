using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterPlan.ViewModels
{
    class OrdersListViewModel : Base.BaseViewModel
    {
        private ObservableCollection<Models.Order> ordersList;
        private ObservableCollection<OrderCardViewModel> ordersCardList;
        public ObservableCollection<OrderCardViewModel> OrdersCardList 
        { 
            get => ordersCardList;
            set => Set(ref ordersCardList, value);
        }

        public OrdersListViewModel()
        {
            Infrastructure.Services.EFDataService eFDataService = new Infrastructure.Services.EFDataService();
            ordersList = eFDataService.GetOrders();
            OrdersCardList = new ObservableCollection<OrderCardViewModel>();
            LoadOrders();
        }
        private void LoadOrders()
        {
            ObservableCollection<OrderCardViewModel> orders = new ObservableCollection<OrderCardViewModel>();
            foreach(Models.Order order in ordersList)
            {
                OrderCardViewModel orderCardViewModel = new OrderCardViewModel(order);
                orders.Add(orderCardViewModel);
            }
            OrdersCardList = new ObservableCollection<OrderCardViewModel>(orders.OrderBy(o => o.Order.Date).OrderBy(o => o.OrderStatus.ID));
        }
    }
}
