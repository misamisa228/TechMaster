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
        private DateTime currentDate;
        public DateTime CurrentDate
        {
            get => currentDate;
            private set => Set(ref currentDate, value);
        }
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

        public MasterCardViewModel(Employee master, DateTime date)
        {
            this.master = master;
            CurrentDate = date;
            LoadOrders();
            MasterEmployment masterEmployment = new MasterEmployment(this);
            EmploymentValue = masterEmployment.EmploymentValue;
            Employment = new Employment(EmploymentValue);
        }
        private void LoadOrders()
        {
            OrdersList = new ObservableCollection<Order>(
                        master.OrderFulfillment
                        .Where(of => of.Date == CurrentDate)
                        .Select(of => of.Order)
                        );
            ObservableCollection<OrderCardViewModel> orders = new ObservableCollection<OrderCardViewModel>();
            foreach (Order order in OrdersList)
            {
                OrderCardViewModel orderCardViewModel = new OrderCardViewModel(order);
                orders.Add(orderCardViewModel);
            }
            OrderCards = new ObservableCollection<OrderCardViewModel>(orders.OrderBy(o => o.Order.Date).OrderBy(o => o.OrderStatus.ID));
        }
    }
}
