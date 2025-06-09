using MasterPlan.Data;
using MasterPlan.Infrastructure.Commands;
using MasterPlan.Infrastructure.Services;
using MasterPlan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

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
            set => Set(ref dateFulfillmment, value);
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

        private ScheludeViewModel currentSchelude;
        private EFDataService efDataService;
        

        public RelatedCommand AddCommand { get; }
        public RelatedCommand CancelCommand { get; }

        public AddOrderFulfillmentWndViewModel(ScheludeViewModel scheludeViewModel, Views.Wnds.AddOrderFulfillmentWnd addOrderFulfillmentWnd, Order order, MasterCardViewModel masterCardViewModel, DateTime selectedDate)
        {
            efDataService = new EFDataService();
            currentSchelude = scheludeViewModel;
            AddOrderFulfillmentWnd = addOrderFulfillmentWnd;

            master = masterCardViewModel.Master;
            this.order = order;

            DateFulfillment = selectedDate.Date;
            StartTime = DateTime.Now.TimeOfDay + new TimeSpan(0, 10, 0);
            EndTime = DateTime.Now.TimeOfDay + new TimeSpan(0,40,0);
            
            MasterCardViewModel = masterCardViewModel;
            OrderCardViewModel = new OrderCardViewModel(order);

            CancelCommand = new RelatedCommand(OnCancelCommandExecuted);
            AddCommand = new RelatedCommand(OnAddOrderFulfillmentCommandExecuted);
        }

        private void OnCancelCommandExecuted(object p)
        {
            AddOrderFulfillmentWnd.Close();
        }
        private void OnAddOrderFulfillmentCommandExecuted(object p)
        {
            StringBuilder errors = CheckDateTime();
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }
            efDataService.AddOrderFulfillment(order.ID, master.ID, dateFulfillmment, startTime, endTime);
            efDataService.ReloadData();
            currentSchelude.ReloadData();
            AddOrderFulfillmentWnd.Close();
        }
        private StringBuilder CheckDateTime()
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
            errors = DateTimeValidation(
                errors, order.Date, 
                dateFulfillmment, 
                startTime, endTime, 
                WorkingDay.StartWorkingDay, 
                WorkingDay.EndWorkingDay);
            DateTime selectedOrderStartTime = dateFulfillmment + startTime;
            DateTime selectedOrderEndTime = dateFulfillmment + endTime;

            foreach (OrderCardViewModel order in MasterCardViewModel.OrderCards)
            {
                DateTime startTime = (order.DateFulfillment + order.StartTime).AddMinutes(-30);
                DateTime endTime = (order.DateFulfillment + order.EndTime).AddMinutes(30);

                if (selectedOrderStartTime < startTime & selectedOrderEndTime > endTime)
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
            return errors;
        }
        private StringBuilder DateTimeValidation(
            StringBuilder errors,
            object orderDateObj,
            object dateFulfillmentObj, 
            object startTimeObj,
            object endTimeObj,
            object startWorkingDayObj,
            object endWorkingDayObj)
        {
            DateTime dateFulfillment = DateTime.MinValue;
            TimeSpan startTime = TimeSpan.Zero;
            TimeSpan endTime = TimeSpan.Zero;
            TimeSpan startWorkingDay = TimeSpan.Zero;
            TimeSpan endWorkingDay = TimeSpan.Zero;
            DateTime orderDate = DateTime.MinValue;

            if (!DateTime.TryParse(dateFulfillmentObj.ToString(), out dateFulfillment))
            {
                errors.AppendLine("Неверный формат ввода даты выполнения. Формат: ДД.ММ.ГГГГ");
                return errors;
            }
            if (!TimeSpan.TryParse(startTimeObj.ToString(), out startTime))
            {
                errors.AppendLine("Неверный формат ввода времени начала. Формат: ЧЧ.ММ");
                return errors;
            }
            if (!TimeSpan.TryParse(endTimeObj.ToString(), out endTime))
            {
                errors.AppendLine("Неверный формат ввода времени начала. Формат: ЧЧ.ММ");
                return errors;
            }
            if (!TimeSpan.TryParse(startWorkingDayObj.ToString(), out startWorkingDay))
            {
                errors.AppendLine("Неверный формат ввода времени начала рабочего дня. Формат: ЧЧ.ММ");
                return errors;
            }
            if (!TimeSpan.TryParse(endWorkingDayObj.ToString(), out endWorkingDay))
            {
                errors.AppendLine("Неверный формат ввода времени окончания рабочего дня. Формат: ЧЧ.ММ");
                return errors;
            }
            if (!DateTime.TryParse(orderDateObj.ToString(), out orderDate))
            {
                errors.AppendLine("Неверный формат ввода даты заказа. Формат: ДД.ММ.ГГГГ");
                return errors;
            }
            if (endTime <= startTime)
            {
                errors.AppendLine("Время начала больше или равно времени окончания выполнения");
            }
            if (dateFulfillment < orderDate)
            {
                errors.AppendLine("Дата начала выполнения меньше даты регистрации заказа");
            }
            if ((dateFulfillment + startTime) < DateTime.Now)
            {
                errors.AppendLine("Дата начала выполнения меньше текущей даты");
            }
            if (startTime < startWorkingDay)
            {
                errors.AppendLine("Начало рабочего дня - 10:00");
            }
            if (endTime > endWorkingDay)
            {
                errors.AppendLine("Конец рабочего дня - 22:00");
            }
            return errors;
        }
    }
}
