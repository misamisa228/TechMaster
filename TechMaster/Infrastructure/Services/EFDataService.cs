using TechMaster.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace TechMaster.Infrastructure.Services
{
    internal class EFDataService
    {
        private MasterPlanDBEntities context;
        public EFDataService()
        {
            context = new MasterPlanDBEntities();
        }
        public ObservableCollection<Order> GetOrders()
        {
            ReloadData();
            return new ObservableCollection<Order>(context.Order.ToList());
        }
        public ObservableCollection<Employee> GetMasters()
        {
            ReloadData();
            return new ObservableCollection<Employee>(context.Employee.Where(e => e.PositionID == 1).ToList());
        }
        
        public ObservableCollection<OrderFulfillment> GetOrderFulfillment()
        {
            ReloadData();
            return new ObservableCollection<OrderFulfillment>(context.OrderFulfillment.ToList());
        }

        public void AddOrderFulfillment(int orderID, int masterID, DateTime date, TimeSpan startTime, TimeSpan endTime)
        {
            OrderFulfillment orderFulfillment = new OrderFulfillment();
            orderFulfillment.OrderID = orderID;
            orderFulfillment.EmployeeID = masterID;
            orderFulfillment.Date = date;
            orderFulfillment.StartTime = startTime;
            orderFulfillment.EndTime = endTime;
            orderFulfillment.IsCanceled = false;
            context.OrderFulfillment.Add(orderFulfillment);
            try
            {
                context.SaveChanges();
                MessageBox.Show("Успешно добавлено!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void ReloadData()
        {
            context = new MasterPlanDBEntities();
        }
    }
}
