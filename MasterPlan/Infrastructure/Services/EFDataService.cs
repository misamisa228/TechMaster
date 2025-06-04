using MasterPlan.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MasterPlan.Infrastructure.Services
{
    internal class EFDataService
    {
        private MasterPlanDBEntities context { get; }
        public EFDataService()
        {
            context = new MasterPlanDBEntities();
        }
        public ObservableCollection<Order> GetOrders()
        {
            return new ObservableCollection<Order>(context.Order.ToList());
        }
        public ObservableCollection<Employee> GetMasters()
        {
            return new ObservableCollection<Employee>(context.Employee.Where(e => e.PositionID == 1).ToList());
        }
        
        public ObservableCollection<OrderFulfillment> GetOrderFulfillment()
        {
            return new ObservableCollection<OrderFulfillment>(context.OrderFulfillment.ToList());
        }
    }
}
