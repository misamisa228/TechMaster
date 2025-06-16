using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechMaster.Models
{
    internal class MasterOrdersList
    {
        private Employee master {  get; }
        private ObservableCollection<Order> ordersList { get; set; }
        private Infrastructure.Services.EFDataService EFDataService { get; }

        public ObservableCollection<Order> OrdersList
        {
            get {  return ordersList; }
        }

        public MasterOrdersList(Employee master)
        {
            this.master = master;
            EFDataService = new Infrastructure.Services.EFDataService();
            SelectOrders();
        }
        private void SelectOrders()
        {
            ordersList = new ObservableCollection<Order>(
                EFDataService.GetOrderFulfillment()
                .Where(of => of.EmployeeID == master.ID)
                .Select(of => of.Order)
                );
        }
    }
}
