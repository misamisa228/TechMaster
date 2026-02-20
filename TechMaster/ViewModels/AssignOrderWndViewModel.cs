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

        private DateTime dateFulfillment;
        public DateTime DateFulfillment
        {
            get => dateFulfillment;
            set => Set(ref dateFulfillment, value);
        }

        private TimeSpan startTime;
        public TimeSpan StartTime
        {
            get { return startTime; }
            set => Set(ref startTime, value);
        }
        public string StartTimeText
        {
            get => StartTime.ToString(@"hh\:mm");
            set
            {
                if (TimeSpan.TryParse(value, out var time))
                {
                    StartTime = time;
                    OnPropertyChanged();
                }
            }
        }

        private TimeSpan endTime;
        public TimeSpan EndTime 
        { 
            get { return endTime; }
            set => Set(ref endTime, value);
        }
        public string EndTimeText
        {
            get => EndTime.ToString(@"hh\:mm");
            set
            {
                if (TimeSpan.TryParse(value, out var time))
                {
                    EndTime = time;
                    OnPropertyChanged();
                }
            }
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
            //список ошибок
            StringBuilder errors = CheckDateTime( //проверка даты и времени выполнения назначаемого заказа
                startTime, //начало выполнения назначаемого заказа
                endTime, //окончание выполнения назначаемого заказа
                dateFulfillment, //дата выполнения назначаемого заказа
                WorkingDay.StartWorkingDay, //начало рабочего дня
                WorkingDay.EndWorkingDay); //окончание рабочего дня

            DateTime selectedOrderStartTime = dateFulfillment + startTime; //дата и время начала выполнения заказа
            DateTime selectedOrderEndTime = dateFulfillment + endTime; //дата и время окончания выполнения заказа
            
            //проверка на отсуствие заказов на время выполнения назначенного заказа
            CheckOrderFulfillmentConflict( 
                selectedOrderStartTime, 
                selectedOrderEndTime, 
                MasterViewModel, //мастер, которому назначается заказ
                ref errors); 
            
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString()); //вывод списка ошибок
                return;
            }
            //если загруженность мастера превышает 90%
            if (CheckMasterEmployment(OrderViewModel,MasterViewModel,startTime,endTime,dateFulfillment)) 
            {
                MessageBox.Show("Загруженность мастера не должна превышать 90%");
                return;
            }
            //если информация по выполнению заказа уже есть в базе
            if (efDataService.GetOrderFulfillment()
                .Where(of => of.EmployeeID == master.ID && of.OrderID == order.ID)
                .FirstOrDefault() is OrderFulfillment orderFulfillment) 
                //изменение существующей записи о выполнении заказа
                efDataService.EditOrderFulfillment(orderFulfillment, dateFulfillment,startTime,endTime); 
            else
                // добавление новой записи о выполнении заказа
                efDataService.AddOrderFulfillment(order.ID, master.ID, dateFulfillment, startTime, endTime);
            
            efDataService.ReloadData(); //обновление контекста данных
            currentEmploymentManagement.ReloadData(); //обновление данных на странице управления занятости
            
            AddOrderFulfillmentWnd.Close(); //закрытие окна назначения заказа
        }

        private StringBuilder CheckDateTime
            (
            TimeSpan startTime, //время начала выполнения заказа
            TimeSpan endTime, //время окончания выполнения заказа
            DateTime dateFulfillment, //дата выполнения заказа
            TimeSpan startWorkingDay, //начало рабочего дня
            TimeSpan endWorkingDay //окончание рабочего дня
            )
        {
            StringBuilder errors = new StringBuilder(); //список ошибок

            if ((dateFulfillment + startTime) < DateTime.Now)
            {
                errors.AppendLine("Дата начала выполнения не может быть раньше текущей даты");
            }
            if (endTime <= startTime)
            {
                errors.AppendLine("Время начала не может быть позже или равно времени окончания выполнения");
            }
            if (startTime < startWorkingDay)
            {
                errors.AppendLine($"Время начала выполнения не может быть раньше или равно началу рабочего дня. " +
                    $"Начало рабочего дня - {startWorkingDay}");
            }
            if (endTime > endWorkingDay)
            {
                errors.AppendLine($"Время окончания выполнения не может быть позже окончания рабочего дня. " +
                    $"Конец рабочего дня - {endWorkingDay}");
            }            
            return errors;
        }

        private void CheckOrderFulfillmentConflict
            (DateTime selectedOrderStartTime, //дата и время начала выполнения заказа
            DateTime selectedOrderEndTime, //дата и время окончания выполнения заказа
            MasterViewModel master, //мастер, которому назначается заказ
            ref StringBuilder errors)
        {
            foreach (OrderViewModel order in master.OrdersList) //перебор списка назначенных мастеру заказов для проверки
            {
                if (order.Order.ID == this.order.ID) //не считать текущий заказ
                    continue;

                DateTime startTime = (order.DateFulfillment + order.StartTime).AddMinutes(-30); //время начала выполнения заказа из списка заказов мастера
                DateTime endTime = (order.DateFulfillment + order.EndTime).AddMinutes(30); //время окончания выполнения заказа из списка заказов мастера

                if (selectedOrderStartTime < endTime & selectedOrderEndTime > startTime) //если назначаемый заказ накладывается на существующий заказ
                {
                    errors.AppendLine($"На {order.StartTime:hh\\:mm}-{order.EndTime:hh\\:mm} уже назначен заказ №{order.Order.ID:D9}");
                    break;
                }
            }
        }
        private bool CheckMasterEmployment(//проверка занятости мастера
            OrderViewModel order, //назначаемый заказ
            MasterViewModel master, //мастер, которому назначается заказ
            TimeSpan startTime, //начало выполнения заказа
            TimeSpan endTime, //окончание выполнения заказа
            DateTime dateFulfillment) //дата выполнения заказа
        {
            //для проверки занятости мастера создаются временные экземпляры добавленного заказа и текущего мастера
            OrderViewModel newOrder = order;
            newOrder.StartTime = startTime;
            newOrder.EndTime = endTime;
            newOrder.DateFulfillment = dateFulfillment;

            MasterViewModel currentMaster = new MasterViewModel(master.Master, dateFulfillment);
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
