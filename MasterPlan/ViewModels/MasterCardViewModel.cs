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
        private Employee master { get; set; }
        private int employmentValue { get; set; }
        private Employment employment { get; set; }
        private ObservableCollection<Order> ordersList { get; set; }
        public ObservableCollection<OrderScheduleCardViewModel> OrderScheduleCards { get; }
        public Employee Master => master;
        public int ID
        {
            get { return master.ID; }
        }
        public int EmploymentValue { get { return employmentValue; } }
        public Employment Employment { get { return employment; } }
        public string FullName
        {
            get
            {
                return $"{master.Person.Surname} {master.Person.FirstName.First()}.{master.Person.Patronymic.First()}.";
            }
        }
        public RelatedCommand AddOrderToMasterCommand { get; }

        public MasterCardViewModel(Employee master)
        {
            this.master = master;
            MasterEmployment masterEmployment = new MasterEmployment(master);
            employmentValue = masterEmployment.EmploymentValue;
            employment = new Employment(EmploymentValue);
            ordersList = new ObservableCollection<Order>(
                this.master.OrderFulfillment
                .Select(of => of.Order)
                );
            OrderScheduleCards = new ObservableCollection<OrderScheduleCardViewModel>();
            LoadOrders();
            AddOrderToMasterCommand = new RelatedCommand(OnAddOrderToMasterCommandExecuted);
        }
        private void LoadOrders()
        {
            foreach (Order order in ordersList)
            {
                OrderScheduleCardViewModel orderCardViewModel = new OrderScheduleCardViewModel(order);
                OrderScheduleCards.Add(orderCardViewModel);
            }
        }
        private void OnAddOrderToMasterCommandExecuted(object p)
        {
            MessageBox.Show("ахахах");
        }

    }
}
