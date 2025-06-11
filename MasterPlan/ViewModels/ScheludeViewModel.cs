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
        private ObservableCollection<MasterViewModel> mastersCardList;
        public ObservableCollection<MasterViewModel> MastersCardList
        {
            get => mastersCardList; 
            private set => Set(ref mastersCardList, value);
        }

        private ObservableCollection<Models.Order> ordersList { get; set; }
        private ObservableCollection<OrderViewModel> ordersCardList;
        public ObservableCollection<OrderViewModel > OrdersCardList
        {
            get => ordersCardList;
            private set => Set(ref ordersCardList, value);
        }

        private OrderViewModel selectedItem;
        public OrderViewModel SelectedItem 
        {
            get => selectedItem;
            set => Set(ref selectedItem, value);
        }
        private DateTime selectedDate;
        public DateTime SelectedDate
        {
            get => selectedDate;
            set 
            {
                Set(ref selectedDate, value);
                ReloadData();
            }
        }

        private EFDataService efDataService { get; }
        public RelatedCommand AddOrderToMasterCommand { get; }
        public RelatedCommand SelectedDateChangeCommand{ get; }

        public ScheludeViewModel()
        {
            efDataService = new EFDataService();
            selectedDate = DateTime.Now.Date;
            ReloadData();
            AddOrderToMasterCommand = new RelatedCommand(OnAddOrderToMasterCommandExecuted);
        }
        private void LoadMasters()
        {
            mastersList = efDataService.GetMasters();
            ObservableCollection<MasterViewModel> masters = new ObservableCollection<MasterViewModel>();
            foreach (Models.Employee master in mastersList)
            {
                MasterViewModel masterCardViewModel = new MasterViewModel(master, SelectedDate);
                masters.Add(masterCardViewModel);
            }
            MastersCardList = new ObservableCollection<MasterViewModel>(masters.OrderBy(m => m.EmploymentValue));
        }
        private void LoadOrders()
        {
            ordersList = efDataService.GetOrders();
            ObservableCollection<OrderViewModel> orders = new ObservableCollection<OrderViewModel>();
            foreach (Models.Order order in ordersList)
            {
                OrderViewModel orderCardViewModel = new OrderViewModel(order);
                if(orderCardViewModel.OrderStatus == Data.OrderStatusList.GetOrderStatuses.Where(os => os.ID == 1).First())
                    orders.Add(orderCardViewModel);
            }
            OrdersCardList = new ObservableCollection<OrderViewModel>(orders.OrderBy(o => o.Order.Date));
        }

        private void OnAddOrderToMasterCommandExecuted(object p)
        {
            MasterViewModel masterCardViewModel = (MasterViewModel)p;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите заказ!");
                return;
            }
            Views.Wnds.AssignOrderWnd addOrderFulfillmentWnd = new Views.Wnds.AssignOrderWnd(this, selectedItem.Order, masterCardViewModel, SelectedDate);
            addOrderFulfillmentWnd.ShowDialog();
        }
        public void ReloadData()
        {
            LoadMasters();
            LoadOrders();
        }
    }
}
