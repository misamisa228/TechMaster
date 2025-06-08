using MasterPlan.Infrastructure.Commands;
using MasterPlan.Infrastructure.Services;
using MasterPlan.ViewModels.Base;
using MasterPlan.Views.Pgs;
using MasterPlan.Views.Wnds;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace MasterPlan.ViewModels
{
    internal class OrderCardViewModel : BaseViewModel
    {
        private Models.Order order;
        public Models.Order Order => order;

        private Models.Client client;
        public Models.Client Client => client;
        
        private Models.OrderStatus orderStatus;
        public Models.OrderStatus OrderStatus
        {
            get => orderStatus; 
            set => Set(ref orderStatus, value);
        }

        private DateTime dateFulfillment;
        public DateTime DateFulfillment
        {
            get => dateFulfillment;
            set => Set(ref dateFulfillment, value);
        }

        private TimeSpan startTime;
        public TimeSpan StartTime
        {
            get => startTime; 
            set => Set(ref startTime, value);
        }

        private TimeSpan endTime;
        public TimeSpan EndTime
        {
            get => endTime;
            set => Set(ref endTime, value);
        }

        public string DateTimeFulfillment
        {
            get
            {
                return $"{DateFulfillment.ToString(@"dd.MM.yyyy")} {StartTime.ToString(@"hh\:mm")} - {EndTime.ToString(@"hh\:mm")}";
            }
        }

        public string SurnameNInitials
        {
            get
            {
                string initials = client.Person.FirstName.First()+"."+ client.Person.Patronymic.First()+".";
                return client.Person.Surname + " " + initials;
            }
        }

        public RelatedCommand OpenOrderInfoPg { get; }

        private void OnOpenOrderInfoPgCommandExecuted(object p)
        {
            FrameNavigationService.NavigateTo(new OrderInfoPg(new OrderInfoPgViewModel(order)));
            //FrameNavigationService.Frame.Navigate(new OrderInfoPg(new OrderInfoPgViewModel(order)));
            //Manager.workingWnd.WorkingWndTitle = ;
        }
        public OrderCardViewModel(Models.Order order)
        {
            this.order = order;
            dateFulfillment = order.OrderFulfillment
                  .Select(s => s.Date)
                  .FirstOrDefault();
            startTime = order.OrderFulfillment
                  .Select(s => s.StartTime)
                  .FirstOrDefault();
            endTime = order.OrderFulfillment
                            .Select(s => s.EndTime)
                            .FirstOrDefault();
            client = order.Client;
            Models.CalculationOrderStatus calculationOrderStatus = new Models.CalculationOrderStatus(order.OrderFulfillment.FirstOrDefault());
            OrderStatus = calculationOrderStatus.OrderStatus;
            OpenOrderInfoPg = new RelatedCommand(OnOpenOrderInfoPgCommandExecuted);
        }
    }
}
