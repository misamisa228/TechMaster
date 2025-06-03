using MasterPlan.Models;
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
        public ObservableCollection<Models.Employee> Masters { get; set; }
        public ObservableCollection<ScheduleItem> ScheduleItems { get; set; }

        public TimetablePgViewModel()
        {
            context = new Infrastructure.Services.EFDataService();
            LoadData();
        }

        private void LoadData()
        {
                Masters = context.GetMasters();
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
                foreach (var master in Masters)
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
        public class ScheduleItem
        {
            public int MasterId { get; set; }
            public string MasterName { get; set; }
            public TimeSpan TimeSlot { get; set; }
            public Order Order { get; set; } // null, если нет заказа
        }

    }
}
