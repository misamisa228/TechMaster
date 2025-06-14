using TechMaster.Data;
using TechMaster.Infrastructure.Commands;
using TechMaster.Infrastructure.Services;
using TechMaster.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace TechMaster.ViewModels
{
    internal class AssignOrderWndViewModel : Base.BaseViewModel
    {
        private Views.Wnds.AssignOrderWnd AddOrderFulfillmentWnd;

        private Employee master;
        private MasterViewModel masterViewModel;
        public MasterViewModel MasterViewModel
        {
            get => masterViewModel;
            private set => Set(ref masterViewModel, value);
        }


        private Order order;
        private OrderViewModel orderViewModel;
        public OrderViewModel OrderViewModel
        {
            get => orderViewModel;
            private set => Set(ref orderViewModel, value);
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

        private EmploymentManagementViewModel currentSchelude;
        private EFDataService efDataService;
        

        public RelatedCommand ConfirmCommand { get; }
        public RelatedCommand CancelCommand { get; }

        public AssignOrderWndViewModel(EmploymentManagementViewModel scheludeViewModel, Views.Wnds.AssignOrderWnd addOrderFulfillmentWnd, Order order, MasterViewModel masterCardViewModel, DateTime selectedDate)
        {
            efDataService = new EFDataService();
            currentSchelude = scheludeViewModel;
            AddOrderFulfillmentWnd = addOrderFulfillmentWnd;

            master = masterCardViewModel.Master;
            this.order = order;

            MasterViewModel = masterCardViewModel;
            OrderViewModel = new OrderViewModel(order);
            
            if(orderViewModel.DateFulfillment != DateTime.MinValue)
            {
                DateFulfillment = orderViewModel.DateFulfillment;
                StartTime = orderViewModel.StartTime; 
                EndTime = orderViewModel.EndTime;
            }

            if (orderViewModel.DateFulfillment == DateTime.MinValue)
            {
                DateFulfillment = selectedDate.Date;
                StartTime = DateTime.Now.TimeOfDay + new TimeSpan(0, 10, 0);
                EndTime = DateTime.Now.TimeOfDay + new TimeSpan(0, 40, 0);
            }

            CancelCommand = new RelatedCommand(OnCancelCommandExecuted);
            ConfirmCommand = new RelatedCommand(OnConfirmAssignOrderCommandExecuted);
        }

        private void OnCancelCommandExecuted(object p)
        {
            AddOrderFulfillmentWnd.Close();
        }
        private void OnConfirmAssignOrderCommandExecuted(object p)
        {
            StringBuilder errors = CheckDateTime();
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }
            if (efDataService.GetOrderFulfillment().Where(of => of.EmployeeID == master.ID && of.OrderID == order.ID).FirstOrDefault() is OrderFulfillment orderFulfillment)
            {
                //if (orderViewModel.OrderStatus.ID == 3)
                //    errors.Append($"Невозможно изменить заказ со статусом {orderViewModel.OrderStatus.Name}");
                //if (orderViewModel.OrderStatus.ID == 4)
                //    errors.Append($"Невозможно изменить заказ со статусом {orderViewModel.OrderStatus.Name}");
                //if (orderViewModel.OrderStatus.ID == 5)
                //    errors.Append($"Невозможно изменить заказ со статусом {orderViewModel.OrderStatus.Name}");
                //if (errors.Length > 0)
                //{
                //    MessageBox.Show(errors.ToString());
                //    return;
                //}
                efDataService.EditOrderFulfillment(orderFulfillment, dateFulfillmment,startTime,endTime);
            }
            else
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

            foreach (OrderViewModel order in MasterViewModel.OrdersList)
            {
                if (order.Order.ID == this.order.ID)
                    continue;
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
            OrderViewModel newOrder = OrderViewModel;
            newOrder.StartTime = StartTime;
            newOrder.EndTime = EndTime;
            newOrder.DateFulfillment = DateFulfillment;
            MasterViewModel currentMaster = new MasterViewModel(MasterViewModel.Master, DateFulfillment);
            currentMaster.OrdersList.Add(newOrder);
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
