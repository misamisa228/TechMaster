using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterPlan.ViewModels
{
    internal class OrderInfoPgViewModel : Base.BaseViewModel
    {
        private readonly Models.Order order;
        private readonly Models.Employee master;
        private readonly Models.Client client;
        public Models.OrderStatus OrderStatus
        {
            get
            {
                return order.OrderFulfillment
                .OrderByDescending(of => of.OrderStatusID)
                .Select(of => of.OrderStatus)
                .First();
            }
        }

        public string ClientPhone
        {
            get
            {
                string phone = client.Person.Phone;
                return $"+7 {phone.Substring(0, 3)} {phone.Substring(3, 3)} {phone.Substring(6, 2)} {phone.Substring(8, 2)}"; ;
            }
        }

        public string StartTime
        {
            get
            {
                TimeSpan startTime = order.OrderFulfillment
                    .Where(of => of.OrderStatusID == 3)
                    .Select(of => of.Time)
                    .FirstOrDefault();
                if (startTime == TimeSpan.Zero)
                {
                    return null;
                }
                return startTime.ToString(@"hh\:mm");
    }
        }
        public string EndTime
        {
            get
            {
                TimeSpan endTime = order.OrderFulfillment
                    .Where(of => of.OrderStatusID == 4)
                    .Select(of => of.Time)
                    .FirstOrDefault();
                if (endTime == TimeSpan.Zero)
                {
                    return null;
                }
                return endTime.ToString(@"hh\:mm");
            }
        }

        public Models.Order Order { get { return order; } }
        public string Master 
        { 
            get 
            { 
                if (master == null)
                    return null;
                return $"{master.Person.Surname} {master.Person.FirstName} {master.Person.Patronymic}"; 
            } 
        }
        public Models.Client Client { get { return client; } }

        public OrderInfoPgViewModel(Models.Order order) 
        {
            this.order = order;
            this.master = order.OrderFulfillment.OrderBy(of => of.OrderStatusID).Select(of => of.Employee).LastOrDefault();
            this.client = order.Client;
        }
    }
}
