using MasterPlan.Models;
using MasterPlan.View.Pgs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterPlan.ViewModels
{
    internal class TimetablePgViewModel : Base.BaseViewModel
    {
        private Infrastructure.Services.EFDataService context { get;set; }
        public ObservableCollection<string> TimeSlots { get; set; }
        public ObservableCollection<Employee> MastersList { get; set; }
        public ObservableCollection<MasterCardViewModel> MasterCardList { get; }
        public ObservableCollection<ScheduleItem> ScheduleItems { get; set; }

        public TimetablePgViewModel()
        {
            context = new Infrastructure.Services.EFDataService();
            MasterCardList = new ObservableCollection<MasterCardViewModel>();
            LoadData();
        }

        private void LoadData()
        {
            MastersList = context.GetMasters();
            LoadMasters();
            var orders = context.GetOrders();

            // Генерация временных слотов
            TimeSlots = new ObservableCollection<string>();
            var time = TimeSpan.FromHours(9);
            while (time < TimeSpan.FromHours(21))
            {
                TimeSlots.Add(time.ToString(@"hh\:mm"));
                time = time.Add(TimeSpan.FromMinutes(60));
            }

            // Заполнение расписания
            var schedule = new ObservableCollection<ScheduleItem>();
            foreach (var master in MastersList)
            {
                foreach (var timeSlot in TimeSlots)
                {
                    var order = orders
                        .SelectMany(o => o.OrderFulfillment)
                        .FirstOrDefault(f => f.EmployeeID == master.ID && f.Time.ToString(@"hh\:mm") == timeSlot);

                    schedule.Add(new ScheduleItem
                    {
                        MasterId = master.ID,
                        MasterName = master.Person.Surname + master.Person.FirstName + master.Person.Patronymic,
                        TimeSlot = TimeSpan.Parse(timeSlot),
                        Order = order?.Order
                    });
                }
            }
            ScheduleItems = schedule;
        }
        private void LoadMasters()
        {
            foreach (Employee master in MastersList)
            {
                MasterCardViewModel masterCardViewModel = new MasterCardViewModel(master);
                MasterCardList.Add(masterCardViewModel);
            }
        }

        public class ScheduleItem
        {
            public int MasterId { get; set; }
            public string MasterName { get; set; }
            public TimeSpan TimeSlot { get; set; }
            public Order Order { get; set; } // null, если нет заказа
        }

    }
}
