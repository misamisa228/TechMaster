using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterPlan.Models
{
    internal class MasterEmployment
    {
        private Employee master { get; set; }

        private int workingHours = 12; 
        private int employmentValue { get; set; }

        public int EmployentValue { get { return employmentValue; } }
        private Infrastructure.Services.EFDataService efDataService { get; set; }

        internal MasterEmployment(Employee employee)
        {
            master = employee;
            efDataService = new Infrastructure.Services.EFDataService();
            CalculateEmploymentValue();
        }

        private void CalculateEmploymentValue()
        {
            ObservableCollection<OrderFulfillment> orderFulfillments = efDataService.GetOrderFulfillment();
            TimeSpan totalDuration = GetTotalWorkDurationForMaster(orderFulfillments);
            employmentValue = (int)Math.Round(totalDuration.TotalHours / workingHours * 100);
        }

        private TimeSpan GetTotalWorkDurationForMaster(ObservableCollection<OrderFulfillment> fulfillments)
        {
            var groupedByOrder = fulfillments
                .Where(f => f.EmployeeID == master.ID)
                .GroupBy(f => f.OrderID);

            TimeSpan totalDuration = TimeSpan.Zero;

            foreach (var group in groupedByOrder)
            {
                var start = group.FirstOrDefault(f => f.OrderStatusID == 3); // В процессе
                var end = group.FirstOrDefault(f => f.OrderStatusID == 4);   // Выполнен

                if (start != null && end != null && end.Time > start.Time)
                {
                    totalDuration += end.Time - start.Time;
                }
            }

            return totalDuration;
        }

    }
}
