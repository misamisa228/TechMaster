using MasterPlan.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations.Builders;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterPlan.ViewModels
{
    internal class OrderScheduleCardViewModel : OrderCardViewModel
    {
        private TimeSpan orderStart { get; }
        private TimeSpan orderEnd { get; }
        public string FulfillmentTime
        {
            get
            {
                return $"{orderStart.ToString(@"hh\:mm")} - {orderEnd.ToString(@"hh\:mm")}";
            }
        }
        public OrderScheduleCardViewModel(Order order)
            : base(order)
        {
            orderStart = order.OrderFulfillment
                              .Select(s => s.StartTime)
                              .FirstOrDefault();
            orderEnd = order.OrderFulfillment
                            .Select(s => s.EndTime)
                            .FirstOrDefault();
        }
    }
}
