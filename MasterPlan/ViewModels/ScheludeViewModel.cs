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
            LoadOrders();
            LoadMasters();
            AddOrderToMasterCommand = new RelatedCommand(OnAddOrderToMasterCommandExecuted);
        }
        private void LoadMasters()
        {
            foreach (Models.Employee master in mastersList)
            {
                MasterCardViewModel masterCardViewModel = new MasterCardViewModel(master);
                MastersCardList.Add(masterCardViewModel);
            }
        }
        private void LoadOrders()
        {
            foreach (Models.Order order in ordersList)
            {
                OrderCardViewModel orderCardViewModel = new OrderCardViewModel(order);
                if(orderCardViewModel.OrderStatus == Data.OrderStatusList.GetOrderStatuses.Where(os => os.ID == 1).First())
                    OrdersCardList.Add(orderCardViewModel);
            }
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
