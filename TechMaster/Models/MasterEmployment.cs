using TechMaster.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechMaster.Models
{
    internal class MasterEmployment
    {
        private Employee master { get; set; }
        private MasterViewModel currentMasterCardViewModel { get; set; }

        private int workingHours = (int)(Data.WorkingDay.EndWorkingDay - Data.WorkingDay.StartWorkingDay).TotalHours; 
        private int employmentValue { get; set; }

        public int EmploymentValue { get { return employmentValue; } }
        private Infrastructure.Services.EFDataService efDataService { get; set; }

        internal MasterEmployment(MasterViewModel masterCardViewModel)
        {
            master = masterCardViewModel.Master;
            this.currentMasterCardViewModel = masterCardViewModel;
            efDataService = new Infrastructure.Services.EFDataService();
            CalculateEmploymentValue();
        }

        private void CalculateEmploymentValue()
        {
            ObservableCollection<OrderViewModel> orderCardViewModels = currentMasterCardViewModel.OrdersList;
            TimeSpan totalDuration = GetTotalWorkDurationForMaster(orderCardViewModels);
            employmentValue = (int)Math.Round(totalDuration.TotalHours / workingHours * 100);
        }

        private TimeSpan GetTotalWorkDurationForMaster(ObservableCollection<OrderViewModel> orderCardViewModels)
        {
            TimeSpan totalDuration = TimeSpan.Zero;

            foreach (OrderViewModel orderFulfillment in orderCardViewModels)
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
