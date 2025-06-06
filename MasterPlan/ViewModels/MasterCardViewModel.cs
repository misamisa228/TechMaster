using MasterPlan.Infrastructure.Commands;
using MasterPlan.Infrastructure.Services;
using MasterPlan.Models;
using MasterPlan.ViewModels.Base;
using MasterPlan.Views.Pgs;
using MasterPlan.Views.Wnds;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Navigation;

namespace MasterPlan.ViewModels
{
    internal class MasterCardViewModel : BaseViewModel
    {
        private Employee master;
        public Employee Master
        {
            get => master;
        }

        private Employment employment;        
        public Employment Employment 
        { 
            get => employment;
            private set => Set(ref employment, value);
        }

        private int employmentValue;        
        public int EmploymentValue 
        { 
            get => employmentValue;
            private set => employmentValue = value;
        }

        private ObservableCollection<Order> ordersList;
        public ObservableCollection<Order> OrdersList
        {
            get => ordersList;
            private set => Set(ref ordersList, value);
        }

        private ObservableCollection<OrderCardViewModel> orderCards;
        public ObservableCollection<OrderCardViewModel> OrderCards 
        { 
            get => orderCards;
            private set => Set(ref orderCards, value);
        }

        public string FullName
        {
            get
            {
                return $"{master.Person.Surname} {master.Person.FirstName.First()}.{master.Person.Patronymic.First()}.";
            }
        }

        public MasterCardViewModel(Employee master)
        {
            this.master = master;
            MasterEmployment masterEmployment = new MasterEmployment(master);
            EmploymentValue = masterEmployment.EmploymentValue;
            Employment = new Employment(EmploymentValue);
            LoadOrders();
        }
        private void LoadOrders()
        {
            OrdersList = new ObservableCollection<Order>(
                        master.OrderFulfillment
                        .Select(of => of.Order)
                        );
            ObservableCollection<OrderScheduleCardViewModel> orders = new ObservableCollection<OrderScheduleCardViewModel>();
            foreach (Order order in ordersList)
            {
                OrderScheduleCardViewModel orderCardViewModel = new OrderScheduleCardViewModel(order);
                orders.Add(orderCardViewModel);
            }
            OrderCards = new ObservableCollection<OrderCardViewModel>(orders.OrderBy(o => o.Order.Date).OrderBy(o => o.OrderStatus.ID));
        }
    }
}
