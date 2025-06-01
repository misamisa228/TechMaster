using System;
using System.Collections.Generic;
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

        public Models.Order Order { get { return order; } }
        public Models.Employee Master { get { return master; } }
        public Models.Client Client { get { return client; } }

        public OrderInfoPgViewModel(Models.Order order) 
        { 
            this.order = order;
            this.master = order.OrderFulfillment.Where(of => of.OrderID == order.ID).Select(of => of.Employee).First();
            this.client = order.Client;
        }
    }
}
