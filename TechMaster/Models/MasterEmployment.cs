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
        private MasterViewModel currentMasterCardViewModel { get; set; }

        //длительность рабочего дня
        private int workingHours = (int)(Data.WorkingDay.EndWorkingDay - Data.WorkingDay.StartWorkingDay).TotalHours; 
        private int employmentValue { get; set; } //процент занятости
        public int EmploymentValue { get { return employmentValue; } }

        internal MasterEmployment(MasterViewModel masterCardViewModel)
        {
            currentMasterCardViewModel = masterCardViewModel;
            CalculateEmploymentValue();
        }

        private void CalculateEmploymentValue()
        {
            ObservableCollection<OrderViewModel> orderCardViewModels = currentMasterCardViewModel.OrdersList;
            TimeSpan totalDuration = GetTotalWorkDurationForMaster(orderCardViewModels); //получение длительности выполнения всех заказов мастера
            employmentValue = (int)Math.Round(totalDuration.TotalHours / workingHours * 100); //расчет процента занятости мастера
        }

        private TimeSpan GetTotalWorkDurationForMaster(ObservableCollection<OrderViewModel> orderCardViewModels)
        {
            TimeSpan totalDuration = TimeSpan.Zero; //длительность выполнения всех заказов мастера

            foreach (OrderViewModel orderFulfillment in orderCardViewModels)
            {
                totalDuration += orderFulfillment.EndTime - orderFulfillment.StartTime; //добавление длительности выполнения заказа
            }
            return totalDuration;
        }
    }
}
