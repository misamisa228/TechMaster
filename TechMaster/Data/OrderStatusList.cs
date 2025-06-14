using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechMaster.Data
{
    internal static class OrderStatusList
    {
        private static ObservableCollection<Models.OrderStatus> orderStatusList = new ObservableCollection<Models.OrderStatus>()
        {
                new Models.OrderStatus(1, "Свободен", "#65F061"),
                new Models.OrderStatus(2, "Назначен мастер", "#7DEBD5"),
                new Models.OrderStatus(3, "В процессе", "#FAE457"),
                new Models.OrderStatus(4, "Выполнен", "#65ACFD"),
                new Models.OrderStatus(5, "Отменен", "#FF865F")
        };
        public static ObservableCollection<Models.OrderStatus> GetOrderStatuses { get { return orderStatusList; } }

    }
}
