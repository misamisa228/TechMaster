using MasterPlan.Infrastructure.Commands;
using MasterPlan.Infrastructure.Services;
using MasterPlan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MasterPlan.ViewModels
{
    internal class AddOrderFulfillmentWndViewModel : Base.BaseViewModel
    {
        private Views.Wnds.AddOrderFulfillmentWnd AddOrderFulfillmentWnd;

        private Employee master;
        private MasterCardViewModel masterCardViewModel;
        public MasterCardViewModel MasterCardViewModel
        {
            get => masterCardViewModel;
            private set => Set(ref masterCardViewModel, value);
        }


        private Order order;
        private OrderCardViewModel orderCardViewModel;
        public OrderCardViewModel OrderCardViewModel
        {
            get => orderCardViewModel;
            private set => Set(ref orderCardViewModel, value);
        }

        private DateTime dateFulfillmment;
        public DateTime DateFulfillment
        {
            get => dateFulfillmment;
            private set => Set(ref dateFulfillmment, value);
        }

        private TimeSpan startTime;
        public TimeSpan StartTime
        {
            get { return startTime; }
            set => Set(ref startTime, value);
        }

        private TimeSpan endTime;
        public TimeSpan EndTime 
        { 
            get { return endTime; }
            set => Set(ref endTime, value);
        }

        private EFDataService efDataService;
        

        public RelatedCommand AddOrderFulfillmentCommand { get; }

        public AddOrderFulfillmentWndViewModel(Views.Wnds.AddOrderFulfillmentWnd addOrderFulfillmentWnd, Order order, MasterCardViewModel masterCardViewModel, DateTime selectedDate)
        {
            efDataService = new EFDataService();
            AddOrderFulfillmentWnd = addOrderFulfillmentWnd;

            master = masterCardViewModel.Master;
            this.order = order;

            DateFulfillment = selectedDate.Date;
            StartTime = DateTime.Now.TimeOfDay;
            EndTime = DateTime.Now.TimeOfDay + new TimeSpan(0,30,0);
            
            MasterCardViewModel = masterCardViewModel;
            OrderCardViewModel = new OrderCardViewModel(order);
            
            AddOrderFulfillmentCommand = new RelatedCommand(OnAddOrderFulfillmentCommandExecuted);
        }

        private void OnAddOrderFulfillmentCommandExecuted(object p)
        {
            StringBuilder errors = new StringBuilder();
            if (master == null)
            {
                errors.AppendLine("Мастера не существует");
            }
            if (order == null)
            {
                errors.AppendLine("Заказа не существует");
            }
            if (dateFulfillmment == null)
            {
                errors.AppendLine("Дата выполнения не указана");
            }
            if (startTime == null)
            {
                errors.AppendLine("Время начала выполнения не указана");
            }
            if (endTime == null)
            {
                errors.AppendLine("Время окончания выполнения не указана");
            }
            if (endTime <= startTime)
            {
                errors.AppendLine("Время начала больше или равно времени окончания выполнения");
            }
            if (dateFulfillmment < order.Date)
            {
                errors.AppendLine("Дата начала выполнения меньше даты регистрации заказа");
            }
            if ((dateFulfillmment + startTime) < DateTime.Now)
            {
                errors.AppendLine("Дата начала выполнения меньше текущей даты");
            }
            DateTime selectedOrderStartTime = dateFulfillmment + startTime;
            DateTime selectedOrderEndTime = dateFulfillmment + endTime;

            foreach (OrderCardViewModel order in MasterCardViewModel.OrderCards)
            {
                DateTime startTime = (order.DateFulfillment + order.StartTime).AddMinutes(-30);
                DateTime endTime = (order.DateFulfillment + order.EndTime).AddMinutes(30);

                if(selectedOrderStartTime < startTime & selectedOrderEndTime > endTime)
                {
                    errors.AppendLine("На данное время уже назначен заказ");
                    break;
                }
                if (selectedOrderEndTime > startTime & selectedOrderEndTime < endTime)
                {
                    errors.AppendLine("На данное время уже назначен заказ");
                    break;
                }
                if (selectedOrderStartTime > startTime & selectedOrderStartTime < endTime)
                {
                    errors.AppendLine("На данное время уже назначен заказ");
                    break;
                }
            }
            OrderCardViewModel newOrder = OrderCardViewModel;
            newOrder.StartTime = StartTime;
            newOrder.EndTime = EndTime;
            newOrder.DateFulfillment = DateFulfillment;
            MasterCardViewModel currentMaster = new MasterCardViewModel(MasterCardViewModel.Master, MasterCardViewModel.CurrentDate);
            currentMaster.OrderCards.Add(newOrder);
            MasterEmployment masterEmployment = new MasterEmployment(currentMaster);
            if (masterEmployment.EmploymentValue > 90)
            {
                errors.AppendLine("Загруженность мастера превышает 90%");
            }
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            efDataService.AddOrderFulfillment(order.ID, master.ID, dateFulfillmment, startTime, endTime);
            efDataService.ReloadData();
            AddOrderFulfillmentWnd.Close();
            FrameNavigationService.NavigationService.Content = new Views.Pgs.ScheludePg();
        }
    }
}
