using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterPlan.Models
{
    internal class CalculationOrderStatus
    {
        private OrderStatus orderStatus { get; }
        
        public OrderStatus OrderStatus { get { return orderStatus; } }
        public CalculationOrderStatus(OrderFulfillment orderFulfillment)
        {
            orderStatus = CalculateOrderStatus(orderFulfillment);
        }
        private OrderStatus CalculateOrderStatus(OrderFulfillment orderFulfillment)
        {
            if (orderFulfillment == null)
                return Data.OrderStatusList.GetOrderStatuses.Where(os => os.ID == 1).FirstOrDefault();
            DateTime startTime = orderFulfillment.Order.Date.Date + orderFulfillment.StartTime;
            DateTime endTime = orderFulfillment.Order.Date.Date + orderFulfillment.EndTime;
            DateTime curentTime = DateTime.Now;
            if (orderFulfillment.IsCanceled == true)
                return Data.OrderStatusList.GetOrderStatuses.Where(os => os.ID == 5).FirstOrDefault();
            if (endTime < curentTime)
                return Data.OrderStatusList.GetOrderStatuses.Where(os => os.ID == 4).FirstOrDefault();
            if (startTime < curentTime & curentTime < endTime)
                return Data.OrderStatusList.GetOrderStatuses.Where(os => os.ID == 3).FirstOrDefault();
            if (curentTime < startTime)
                return Data.OrderStatusList.GetOrderStatuses.Where(os => os.ID == 2).FirstOrDefault();
            return null;
        }
    }
}
