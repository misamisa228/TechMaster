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

        private EmploymentManagementViewModel currentEmploymentManagement;
        private EFDataService efDataService;
        

        public RelatedCommand ConfirmCommand { get; }
        public RelatedCommand CancelCommand { get; }

        public AssignOrderWndViewModel(EmploymentManagementViewModel scheludeViewModel, Views.Wnds.AssignOrderWnd addOrderFulfillmentWnd, Order order, MasterViewModel masterCardViewModel, DateTime selectedDate)
        {
            efDataService = new EFDataService();
            currentEmploymentManagement = scheludeViewModel;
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
            StringBuilder errors = CheckDateTime(); //список ошибок
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString()); //вывод списка ошибок
                return;
            }
            if (CheckMasterEmployment()) //проверка загруженности мастера
            {
                MessageBox.Show("Загруженность мастера не должна превышать 90%");
                return;
            }
            if (efDataService.GetOrderFulfillment()
                .Where(of => of.EmployeeID == master.ID && of.OrderID == order.ID)
                .FirstOrDefault() is OrderFulfillment orderFulfillment)
            {
                //изменение существующей записи о выполнении заказа
                efDataService.EditOrderFulfillment(orderFulfillment, dateFulfillmment,startTime,endTime); 
            }
            else
            {
                // добавление новой записи о выполнении заказа
                efDataService.AddOrderFulfillment(order.ID, master.ID, dateFulfillmment, startTime, endTime);
            }
            
            efDataService.ReloadData(); //обновление контекста данных
            currentEmploymentManagement.ReloadData(); //обновление данных на странице управления занятости
            
            AddOrderFulfillmentWnd.Close();
        }
        private StringBuilder CheckDateTime()
        {
            StringBuilder errors = new StringBuilder();

            errors = DateTimeValidation( //валидация даты и времени
                errors, 
                order.Date,
                dateFulfillmment, //введенная дата выполнения
                startTime, //введенное время начала выполнения
                endTime, //введенное время окончания выполнения
                WorkingDay.StartWorkingDay, 
                WorkingDay.EndWorkingDay);
            if (errors.Length > 0)
            {
                return errors;
            }

            if ((DateFulfillment + startTime) < DateTime.Now)
            {
                errors.AppendLine("Дата начала выполнения не может быть раньше текущей даты");
            }
            if (endTime <= startTime)
            {
                errors.AppendLine("Время начала не может быть позже или равно времени окончания выполнения");
            }
            if (startTime < WorkingDay.StartWorkingDay)
            {
                errors.AppendLine($"Время начала выполнения не может быть раньше или равно началу рабочего дня. " +
                    $"Начало рабочего дня - {WorkingDay.StartWorkingDay}");
            }
            if (endTime > WorkingDay.EndWorkingDay)
            {
                errors.AppendLine($"Время окончания выполнения не может быть позже окончания рабочего дня. " +
                    $"Конец рабочего дня - {WorkingDay.EndWorkingDay}");
            }
            if(errors.Length > 0)
            {
                return errors;
            }

            DateTime selectedOrderStartTime = dateFulfillmment + startTime;
            DateTime selectedOrderEndTime = dateFulfillmment + endTime;

            foreach (OrderViewModel order in MasterViewModel.OrdersList) //перебор списка назначенных мастеру заказов для проверки
            {
                if (order.Order.ID == this.order.ID) //не считать текущий заказ
                    continue;

                DateTime startTime = (order.DateFulfillment + order.StartTime).AddMinutes(-30);
                DateTime endTime = (order.DateFulfillment + order.EndTime).AddMinutes(30);

                if (selectedOrderStartTime < endTime & selectedOrderEndTime > startTime)
                {
                    errors.AppendLine($"На {order.StartTime:hh\\:mm}-{order.EndTime:hh\\:mm} уже назначен заказ №{order.Order.ID:D9}");
                    break;
                }
            }

            return errors;
        }
        private StringBuilder DateTimeValidation(
            StringBuilder errors,
            DateTime orderDate,
            object dateFulfillmentObj,
            object startTimeObj,
            object endTimeObj,
            TimeSpan startWorkingDay,
            TimeSpan endWorkingDay)
        {
            DateTime dateFulfillment = DateTime.MinValue;
            TimeSpan startTime = TimeSpan.Zero;
            TimeSpan endTime = TimeSpan.Zero;

            if (!DateTime.TryParse(dateFulfillmentObj.ToString(), out dateFulfillment))
            {
                errors.AppendLine("Неверный формат ввода даты. Формат: ДД.ММ.ГГГГ");
            }
            if (!(TimeSpan.TryParse(startTimeObj.ToString(), out startTime) && TimeSpan.TryParse(endTimeObj.ToString(), out endTime)))
            {
                errors.AppendLine("Неверный формат ввода времени. Формат: ЧЧ.ММ");
            }
            return errors;
        }

        private bool CheckMasterEmployment()
        {
            //для проверки занятости мастера создаются временные экземпляры добавленного заказа и текущего мастера
            OrderViewModel newOrder = OrderViewModel;
            newOrder.StartTime = StartTime;
            newOrder.EndTime = EndTime;
            newOrder.DateFulfillment = DateFulfillment;

            MasterViewModel currentMaster = new MasterViewModel(MasterViewModel.Master, DateFulfillment);
            currentMaster.OrdersList.Add(newOrder);

            MasterEmployment masterEmployment = new MasterEmployment(currentMaster);//рассчет занятости мастера

            if (masterEmployment.EmploymentValue > 95) //если занятость больше 95
            {
                return true;
            }
            return false;
        }
    }
}
