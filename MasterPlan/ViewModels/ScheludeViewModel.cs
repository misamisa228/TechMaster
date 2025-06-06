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
        public ObservableCollection<MasterCardViewModel> MastersCardList { get; }
        private ObservableCollection<Models.Order> ordersList { get; set; }
        public ObservableCollection<OrderCardViewModel> OrdersCardList { get; }
        private EFDataService EFDataService { get; }

        private OrderCardViewModel selectedItem { get; set; }
        public OrderCardViewModel SelectedItem 
        {
            get { return selectedItem; }
            set { selectedItem = value; }
        }

        public RelatedCommand AddOrderToMasterCommand { get; }

        public ScheludeViewModel()
        {
            EFDataService = new EFDataService();
            mastersList = EFDataService.GetMasters();
            MastersCardList = new ObservableCollection<MasterCardViewModel>();
            ordersList = EFDataService.GetOrders();
            OrdersCardList = new ObservableCollection<OrderCardViewModel>();
            OrdersCardList = LoadOrders();
            MastersCardList = LoadMasters();
            AddOrderToMasterCommand = new RelatedCommand(OnAddOrderToMasterCommandExecuted);
        }
        private ObservableCollection<MasterCardViewModel> LoadMasters()
        {
            ObservableCollection<MasterCardViewModel> masters = new ObservableCollection<MasterCardViewModel>();
            foreach (Models.Employee master in mastersList)
            {
                MasterCardViewModel masterCardViewModel = new MasterCardViewModel(master);
                masters.Add(masterCardViewModel);
            }
            return new ObservableCollection<MasterCardViewModel>(masters.OrderBy(m => m.EmploymentValue));
        }
        private ObservableCollection<OrderCardViewModel> LoadOrders()
        {
            ObservableCollection<OrderCardViewModel> orders = new ObservableCollection<OrderCardViewModel>();
            foreach (Models.Order order in ordersList)
            {
                OrderCardViewModel orderCardViewModel = new OrderCardViewModel(order);
                if(orderCardViewModel.OrderStatus == Data.OrderStatusList.GetOrderStatuses.Where(os => os.ID == 1).First())
                    orders.Add(orderCardViewModel);
            }
            return new ObservableCollection<OrderCardViewModel>(orders.OrderBy(o => o.Date));
        }

        private void OnAddOrderToMasterCommandExecuted(object p)
        {
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите заказ!");
                return;
            }
            Views.Wnds.AddOrderFulfillmentWnd addOrderFulfillmentWnd = new Views.Wnds.AddOrderFulfillmentWnd(selectedItem.Order, (p as MasterCardViewModel).Master);
            addOrderFulfillmentWnd.Show();
        }
    }
}
