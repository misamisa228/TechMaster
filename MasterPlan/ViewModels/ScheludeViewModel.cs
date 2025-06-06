using MasterPlan.Infrastructure.Commands;
using MasterPlan.Infrastructure.Services;
using MasterPlan.Views.Pgs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace MasterPlan.ViewModels
{
    internal class ScheludeViewModel : Base.BaseViewModel
    {
        private  ObservableCollection<Models.Employee> mastersList { get; set; }
        private ObservableCollection<MasterCardViewModel> mastersCardList;
        public ObservableCollection<MasterCardViewModel> MastersCardList
        {
            get => mastersCardList; 
            private set => Set(ref mastersCardList, value);
        }

        private ObservableCollection<Models.Order> ordersList { get; set; }
        private ObservableCollection<OrderCardViewModel> ordersCardList;
        public ObservableCollection<OrderCardViewModel > OrdersCardList
        {
            get => ordersCardList;
            private set => Set(ref ordersCardList, value);
        }
        private EFDataService efDataService { get; }

        private OrderCardViewModel selectedItem;
        public OrderCardViewModel SelectedItem 
        {
            get => selectedItem;
            set => Set(ref selectedItem, value);
        }

        public RelatedCommand AddOrderToMasterCommand { get; }

        public ScheludeViewModel()
        {
            efDataService = new EFDataService();
            LoadMasters();
            LoadOrders();
            AddOrderToMasterCommand = new RelatedCommand(OnAddOrderToMasterCommandExecuted);
        }
        public void LoadMasters()
        {
            mastersList = efDataService.GetMasters();
            ObservableCollection<MasterCardViewModel> masters = new ObservableCollection<MasterCardViewModel>();
            foreach (Models.Employee master in mastersList)
            {
                MasterCardViewModel masterCardViewModel = new MasterCardViewModel(master);
                masters.Add(masterCardViewModel);
            }
            MastersCardList = new ObservableCollection<MasterCardViewModel>(masters.OrderBy(m => m.EmploymentValue));
        }
        public void LoadOrders()
        {
            ordersList = efDataService.GetOrders();
            ObservableCollection<OrderCardViewModel> orders = new ObservableCollection<OrderCardViewModel>();
            foreach (Models.Order order in ordersList)
            {
                OrderCardViewModel orderCardViewModel = new OrderCardViewModel(order);
                if(orderCardViewModel.OrderStatus == Data.OrderStatusList.GetOrderStatuses.Where(os => os.ID == 1).First())
                    orders.Add(orderCardViewModel);
            }
            OrdersCardList = new ObservableCollection<OrderCardViewModel>(orders.OrderBy(o => o.Order.Date));
        }

        private void OnAddOrderToMasterCommandExecuted(object p)
        {
            MasterCardViewModel masterCardViewModel = (MasterCardViewModel)p;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите заказ!");
                return;
            }
            Views.Wnds.AddOrderFulfillmentWnd addOrderFulfillmentWnd = new Views.Wnds.AddOrderFulfillmentWnd(selectedItem.Order, masterCardViewModel.Master);
            addOrderFulfillmentWnd.Show();
        }
    }
}
