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
    public class EFDataService
    {
        private Models.MasterPlanDBEntities context;
        public EFDataService()
        {
            context = new Models.MasterPlanDBEntities();
        }
        public ObservableCollection<Models.Order> GetOrders()
        {
            return new ObservableCollection<Models.Order>(context.Order
                .Select(o => new
                {
                    Order = o,
                    LastFulfillment = o.OrderFulfillment
                                        .OrderByDescending(of => of.OrderStatusID)
                                        .FirstOrDefault()
                })
                .OrderBy(x => x.LastFulfillment.OrderStatusID)
                .Select(x => x.Order)
                .ToList());
        }
        public ObservableCollection<Models.Employee> GetMasters()
        {
            return new ObservableCollection<Models.Employee>(context.Employee.Where(e => e.PositionID == 1).ToList());
        }
        public List<Models.OrderStatus> GetOrderStatuses()
        {
            return context.OrderStatus.ToList();
        }
        public ObservableCollection<Models.OrderFulfillment> GetOrderFulfillment()
        {
            return new ObservableCollection<Models.OrderFulfillment>(
                context.OrderFulfillment.ToList()
                );
        }
    }
}
