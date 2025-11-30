using TechMaster.Infrastructure.Commands;
using TechMaster.Infrastructure.Services;
using TechMaster.Models;
using TechMaster.ViewModels.Base;
using TechMaster.Views.Pgs;
using TechMaster.Views.Wnds;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Navigation;

namespace TechMaster.ViewModels
{
    internal class MasterViewModel : BaseViewModel
    {
        private readonly Employee master;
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

        private ObservableCollection<OrderViewModel> ordersList;
        public ObservableCollection<OrderViewModel> OrdersList 
        { 
            get => ordersList;
            private set => Set(ref ordersList, value);
        }

        public string FullName
        {
            get
            {
                return $"{master.Person.Surname} {master.Person.FirstName} {master.Person.Patronymic}";
            }
        }

        public MasterViewModel(Employee master, DateTime date)
        {
            this.master = master;
            LoadOrders(date);
            MasterEmployment masterEmployment = new MasterEmployment(this);
            EmploymentValue = masterEmployment.EmploymentValue;
            Employment = new Employment(EmploymentValue);
        }
        private void LoadOrders(DateTime currentDate)
        {
            ObservableCollection<Order> ordersList = new ObservableCollection<Order>(
                        master.OrderFulfillment
                        .Where(of => of.Date.Equals(currentDate))
                        .Select(of => of.Order)
                        );
            ObservableCollection<OrderViewModel> ordersViewModelsList = new ObservableCollection<OrderViewModel>();
            foreach (Order order in ordersList)
            {
                if (new CalculationOrderStatus(order.OrderFulfillment.FirstOrDefault()).OrderStatus.ID == 5)
                    continue;
                OrderViewModel orderCardViewModel = new OrderViewModel(order);
                ordersViewModelsList.Add(orderCardViewModel);
            }
            OrdersList = new ObservableCollection<OrderViewModel>(ordersViewModelsList.OrderBy(o => o.Order.Date).OrderBy(o => o.OrderStatus.ID).OrderBy(o => o.StartTime));
        }
    }
}
