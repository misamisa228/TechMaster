using MasterPlan.Infrastructure.Services;
using MasterPlan.Models;
using MasterPlan.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterPlan.ViewModels
{
    internal class ScheduleViewModel : BaseViewModel
    {
        private ObservableCollection<Employee> masters {  get; }
        private ObservableCollection<Order> orders { get; }
        public ObservableCollection<string> TimeSlots { get; set; }
        public ObservableCollection<MasterCardViewModel> MasterCards { get; set; }
        public ObservableCollection<OrderScheduleCardViewModel> OrderCards { get; set; }

        private readonly TimeSpan interval = TimeSpan.FromMinutes(30);
        private readonly TimeSpan workStart = new TimeSpan(8, 0, 0);
        private readonly TimeSpan workEnd = new TimeSpan(20, 0, 0);

        public ScheduleViewModel()
        {
            EFDataService eFDataService = new EFDataService();
            masters = new ObservableCollection<Employee>(eFDataService.GetMasters().ToList());
            orders = new ObservableCollection<Order>(eFDataService.GetOrders().ToList());
            GenerateTimeSlots();
            MasterCards = new ObservableCollection<MasterCardViewModel>(masters.Select(m => new MasterCardViewModel(m)));
            OrderCards = new ObservableCollection<OrderScheduleCardViewModel>();

            foreach (var order in orders)
            {
                var vm = new OrderScheduleCardViewModel(order);
                CalculateCanvasPosition(vm);
                OrderCards.Add(vm);
            }
        }

        private void GenerateTimeSlots()
        {
            TimeSlots = new ObservableCollection<string>();
            var time = workStart;
            while (time < workEnd)
            {
                TimeSlots.Add(time.ToString(@"hh\:mm"));
                time += interval;
            }
        }

        private void CalculateCanvasPosition(OrderScheduleCardViewModel vm)
        {
            TimeSpan start = vm.OrderStart;
            TimeSpan end = vm.OrderEnd;

            int slotWidth = 100;
            int slotHeight = 110;

            int columnIndex = (int)((start - workStart).TotalMinutes / interval.TotalMinutes);
            int span = (int)((end - start).TotalMinutes / interval.TotalMinutes);

            int rowIndex = MasterCards.ToList().FindIndex(m => m.ID == vm.MasterID);

            vm.CanvasLeft = columnIndex * slotWidth;
            vm.CanvasTop = rowIndex * slotHeight;
            vm.Width = span * slotWidth;
            vm.Height = slotHeight;
        }
    }
}
