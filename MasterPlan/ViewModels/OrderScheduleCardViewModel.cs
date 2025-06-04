using MasterPlan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterPlan.ViewModels
{
    internal class OrderScheduleCardViewModel : OrderCardViewModel
    {
        public TimeSpan OrderStart { get; }
        public TimeSpan OrderEnd { get; }
        public int? MasterID { get; }

        public double CanvasLeft { get; set; }
        public double CanvasTop { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        
        public OrderScheduleCardViewModel(Order order)
            : base(order)
        {
            MasterID = order.OrderFulfillment.Select(of => of.EmployeeID).First();
            OrderStart = order.OrderFulfillment
                              .Where(s => s.OrderStatusID == 3)
                              .Select(s => s.Time)
                              .FirstOrDefault();
            OrderEnd = order.OrderFulfillment
                            .Where(s => s.OrderStatusID == 4)
                            .Select(s => s.Time)
                            .FirstOrDefault();
        }
    }
}
