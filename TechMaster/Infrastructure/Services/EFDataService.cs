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
using System.Data.Entity.Migrations;
using Microsoft.Win32.SafeHandles;
using System.Data.Entity.Validation;

namespace TechMaster.Infrastructure.Services
{
    internal class EFDataService
    {
        private TechMasterDBEntities context;
        public EFDataService()
        {
            context = new TechMasterDBEntities();
        }
        public ObservableCollection<Employee> GetManagers()
        {
            return new ObservableCollection<Employee>(context.Employee.Where(e => e.PositionID == 2).ToList());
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
                MessageBox.Show("Заказ успешно назначен");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
        public void EditOrderFulfillment(OrderFulfillment orderFulfillment, DateTime date, TimeSpan startTime, TimeSpan endTime)
        {
            orderFulfillment.Date = date;
            orderFulfillment.StartTime = startTime;
            orderFulfillment.EndTime = endTime;
            try
            {
                context.SaveChanges();
                MessageBox.Show("Назначение заказа успешно изменено");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
        public void DeleteOrderFulfillment(OrderFulfillment orderFulfillment)
        {
            context.OrderFulfillment.Remove(orderFulfillment);
            try
            {
                context.SaveChanges();
                MessageBox.Show("Назначение заказа успешно удалено");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
        public void ReloadData()
        {
            context = new TechMasterDBEntities();
        }
    }
}
