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

        public int EmploymentValue { get { return employmentValue; } }
        private Infrastructure.Services.EFDataService efDataService { get; set; }

        internal MasterEmployment(Employee employee)
        {
            master = employee;
            efDataService = new Infrastructure.Services.EFDataService();
            CalculateEmploymentValue();
        }

        private void CalculateEmploymentValue()
        {
            ObservableCollection<OrderFulfillment> orderFulfillments = new ObservableCollection<OrderFulfillment>(efDataService.GetOrderFulfillment().Where(of => of.EmployeeID == master.ID));
            TimeSpan totalDuration = GetTotalWorkDurationForMaster(orderFulfillments);
            employmentValue = (int)Math.Round(totalDuration.TotalHours / workingHours * 100);
        }

        private TimeSpan GetTotalWorkDurationForMaster(ObservableCollection<OrderFulfillment> orderFulfillments)
        {
            TimeSpan totalDuration = TimeSpan.Zero;

            foreach (OrderFulfillment orderFulfillment in orderFulfillments)
            {
                TimeSpan startTime = orderFulfillment.StartTime;
                TimeSpan endTime = orderFulfillment.EndTime;

                if (startTime != null && endTime != null && endTime > startTime)
                {
                    totalDuration += endTime - startTime;
                }
            }

            return totalDuration;
        }

    }
}
