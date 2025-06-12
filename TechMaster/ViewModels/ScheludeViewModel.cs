using TechMaster.Infrastructure.Commands;
using TechMaster.Infrastructure.Services;
using TechMaster.Views.Pgs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using TechMaster.Models;

namespace TechMaster.ViewModels
{
    internal class ScheludeViewModel : Base.BaseViewModel
    {
        private ObservableCollection<MasterViewModel> mastersList;
        public ObservableCollection<MasterViewModel> MastersList
        {
            get => mastersList; 
            private set => Set(ref mastersList, value);
        }

        private ObservableCollection<OrderViewModel> ordersList;
        public ObservableCollection<OrderViewModel > OrdersList
        {
            get => ordersList;
            private set => Set(ref ordersList, value);
        }

        private OrderViewModel selectedOrder;
        public OrderViewModel SelectedOrder 
        {
            get => selectedOrder;
            set => Set(ref selectedOrder, value);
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
        public RelatedCommand AssignOrderToMasterCommand { get; }
        public RelatedCommand EditAssignedOrderCommand { get; }
        public RelatedCommand DeleteAssignedOrderCommand { get; }

        public ScheludeViewModel()
        {
            efDataService = new EFDataService();
            selectedDate = DateTime.Now.Date;
            ReloadData();
            AssignOrderToMasterCommand = new RelatedCommand(OnAssignOrderToMasterCommandExecuted);
            EditAssignedOrderCommand = new RelatedCommand(OnEditAssignedOrderCommandExecuted);
            DeleteAssignedOrderCommand = new RelatedCommand(OnDeleteAssignedOrderCommandExecuted);
        }
        public void ReloadData()
        {
            LoadMasters();
            LoadOrders();
        }
        private void LoadMasters()
        {
            ObservableCollection<Employee> mastersList = efDataService.GetMasters();
            ObservableCollection<MasterViewModel> masters = new ObservableCollection<MasterViewModel>();
            foreach (Models.Employee master in mastersList)
            {
                MasterViewModel masterCardViewModel = new MasterViewModel(master, SelectedDate);
                masters.Add(masterCardViewModel);
            }
            MastersList = new ObservableCollection<MasterViewModel>(masters.OrderBy(m => m.EmploymentValue));
        }
        private void LoadOrders()
        {
            ObservableCollection<Order> ordersList = efDataService.GetOrders();
            ObservableCollection<OrderViewModel> orders = new ObservableCollection<OrderViewModel>();
            foreach (Models.Order order in ordersList)
            {
                OrderViewModel orderCardViewModel = new OrderViewModel(order);
                if(orderCardViewModel.OrderStatus == Data.OrderStatusList.GetOrderStatuses.Where(os => os.ID == 1).First())
                    orders.Add(orderCardViewModel);
            }
            OrdersList = new ObservableCollection<OrderViewModel>(orders.OrderBy(o => o.Order.Date));
        }

        private void OnAssignOrderToMasterCommandExecuted(object p)
        {
            MasterViewModel master = (MasterViewModel)p;
            if (selectedOrder == null)
            {
                MessageBox.Show("Выберите заказ!");
                return;
            }
            Views.Wnds.AssignOrderWnd addOrderFulfillmentWnd = new Views.Wnds.AssignOrderWnd(this, selectedOrder.Order, master, SelectedDate);
            addOrderFulfillmentWnd.ShowDialog();
        }
        private void OnEditAssignedOrderCommandExecuted(object p)
        {
            Tuple<MasterViewModel, OrderViewModel> tuple = p as Tuple<MasterViewModel, OrderViewModel>;
            MasterViewModel master = tuple.Item1;
            OrderViewModel order = tuple.Item2;
            if (order.OrderStatus.ID == 3 || order.OrderStatus.ID == 4 || order.OrderStatus.ID == 5)
            {
                MessageBox.Show($"Невозможно изменить назначенный заказ со статусом '{order.OrderStatus.Name}'");
                return;
            }
            Views.Wnds.AssignOrderWnd addOrderFulfillmentWnd = new Views.Wnds.AssignOrderWnd(this, order.Order, master, SelectedDate);
            addOrderFulfillmentWnd.ShowDialog();
        }
        private void OnDeleteAssignedOrderCommandExecuted(object p)
        {
            Tuple<MasterViewModel, OrderViewModel> tuple = p as Tuple<MasterViewModel, OrderViewModel>;
            OrderViewModel order = tuple.Item2;
            if (order.OrderStatus.ID == 3 || order.OrderStatus.ID == 4 || order.OrderStatus.ID == 5)
            {
                MessageBox.Show($"Невозможно удалить назначенный заказ со статусом '{order.OrderStatus.Name}'");
                return;
            }
            efDataService.DeleteOrderFulfillment(efDataService.GetOrderFulfillment().Where(of => of.OrderID == order.Order.ID).First());
            ReloadData();
        }
    }
}
