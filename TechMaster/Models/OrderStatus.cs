using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechMaster.Models
{
    internal class OrderStatus
    {
        private int id { get; set; }
        private string name { get; set; }
        private string color { get; set; }

        public int ID { get { return id; } }
        public string Name { get {  return name; } }
        public string Color { get { return color; } }

        public OrderStatus(int id, string name, string color)
        {
            this.id = id;
            this.name = name;
            this.color = color;
        }

    }
}
