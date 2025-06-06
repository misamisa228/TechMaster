using MasterPlan.Infrastructure.Commands;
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
        private Views.Wnds.AddOrderFulfillmentWnd AddOrderFulfillmentWnd {  get; }
        private Models.Employee master { get; set; }
        private Models.Order order { get; set; }
        private MasterCardViewModel masterCardViewModel { get; set; }
        private OrderScheduleCardViewModel orderScheduleCardViewModel { get; set; }
        private DateTime dateFulfillmment { get; set; }
        private TimeSpan startTime { get; set; }
        private TimeSpan endTime { get; set; }

        public MasterCardViewModel Master 
        { 
            get {  return masterCardViewModel; } 
        }
        public OrderScheduleCardViewModel Order
        {
            get { return orderScheduleCardViewModel; }
        }
        public DateTime DateFulfillment
        {
            get { return dateFulfillmment; }
            set { dateFulfillmment = value; }
        }
        public TimeSpan StartTime
        {
            get { return startTime; }
            set { startTime = value; }
        }
        public TimeSpan EndTime 
        { 
            get { return endTime; }
            set { endTime = value; }
        }

        public RelatedCommand AddOrderFulfillmentCommand { get; }

        public AddOrderFulfillmentWndViewModel(Views.Wnds.AddOrderFulfillmentWnd addOrderFulfillmentWnd, Models.Order order, Models.Employee master)
        {
            AddOrderFulfillmentWnd = addOrderFulfillmentWnd;
            this.master = master;
            this.order = order;
            masterCardViewModel = new MasterCardViewModel(master);
            orderScheduleCardViewModel = new OrderScheduleCardViewModel(order);
            AddOrderFulfillmentCommand = new RelatedCommand(OnAddOrderFulfillmentCommandExecuted);
        }

        private void OnAddOrderFulfillmentCommandExecuted(object p)
        {
            Infrastructure.Services.EFDataService eFDataService = new Infrastructure.Services.EFDataService();
            if (master != null && order != null && dateFulfillmment != null && startTime != null && endTime != null && endTime > startTime && (dateFulfillmment + startTime) > DateTime.Now)
                eFDataService.AddOrderFulfillment(order.ID, master.ID, dateFulfillmment, startTime, endTime);
            else
            {
                MessageBox.Show("Введите все данные правильно!");
                return;
            }
            AddOrderFulfillmentWnd.Close();
        }
    }
}
