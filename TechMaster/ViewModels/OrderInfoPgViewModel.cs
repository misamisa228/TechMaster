using TechMaster.Infrastructure.Commands;
using TechMaster.Infrastructure.Commands.Base;
using TechMaster.Infrastructure.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace TechMaster.ViewModels
{
    internal class OrderInfoPgViewModel : Base.BaseViewModel
    {
        private Models.Order order {  get; }
        private Models.Employee master {  get; }
        private Models.Client client { get; }
        private Models.OrderStatus orderStatus { get; }
        private DateTime dateFulfillment { get; }
        private TimeSpan startTime { get; }
        private TimeSpan endTime { get; }

        public Models.OrderStatus OrderStatus => orderStatus;

        public string ClientPhone
        {
            get
            {
                string phone = client.Person.Phone;
                return $"+7 {phone.Substring(0, 3)} {phone.Substring(3, 3)} {phone.Substring(6, 2)} {phone.Substring(8, 2)}"; ;
            }
        }

        public string DateFulfillment { get { return dateFulfillment.ToString(@"dd.MM.yyyy"); } }
        public string StartTime { get { return startTime.ToString(@"hh\:mm"); } }
        public string EndTime { get { return endTime.ToString(@"hh\:mm"); } }
        public Models.Order Order { get { return order; } }
        public string Master 
        { 
            get 
            { 
                if (master != null)
                    return $"{master.Person.Surname} {master.Person.FirstName} {master.Person.Patronymic}";
                return null;
            } 
        }
        public Models.Client Client { get { return client; } }

        public RelatedCommand GoBackComand { get; }
        public OrderInfoPgViewModel(Models.Order order) 
        {
            this.order = order;
            master = order.OrderFulfillment.Select(of => of.Employee).FirstOrDefault();
            client = order.Client;
            Models.CalculationOrderStatus calculationOrderStatus = new Models.CalculationOrderStatus(order.OrderFulfillment.FirstOrDefault());
            orderStatus = calculationOrderStatus.OrderStatus;
            dateFulfillment = order.OrderFulfillment
                .Select(of => of.Date)
                .FirstOrDefault();
            startTime = order.OrderFulfillment
                .Select(of => of.StartTime)
                .FirstOrDefault();
            endTime = order.OrderFulfillment
                .Select(of => of.EndTime)
                .FirstOrDefault();
            GoBackComand = new RelatedCommand(OnGoBackCommandExecuted);
        }

        private void OnGoBackCommandExecuted(object p)
        {
            FrameNavigationService.Frame.GoBack();
            Manager.workingWnd.WorkingWndTitle = FrameNavigationService.PreviousPage.Title;
        }
    }
}
