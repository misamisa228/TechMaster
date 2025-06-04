using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterPlan.Data
{
    internal static class OrderStatusList
    {
        private static ObservableCollection<Models.OrderStatus> orderStatusList = new ObservableCollection<Models.OrderStatus>()
        {
                new Models.OrderStatus(1, "Свободен", "#2CDA26"),
                new Models.OrderStatus(2, "Назначен мастер", "#19DAD7"),
                new Models.OrderStatus(3, "В процессе", "#F1D312"),
                new Models.OrderStatus(4, "Выполнен", "#1F88FF"),
                new Models.OrderStatus(5, "Отменен", "#E74510")
        };
        public static ObservableCollection<Models.OrderStatus> GetOrderStatuses { get { return orderStatusList; } }

    }
}
