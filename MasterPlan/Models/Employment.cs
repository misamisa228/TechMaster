using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterPlan.Models
{
    internal class Employment
    {
        private int value { get; set; }
        private string color {  get; set; }

        public int Value { get { return value; } }
        public string Color { get { return color; } }
        internal Employment(int employmentValue)
        {
            value = employmentValue;
            CalculateColor();
        }

        private void CalculateColor()
        {
            if (value < 85)
                color = "#2CDA26";
            if (value >= 80 && value < 95)
                color = "#F1D312";
            if (value >= 95)
                color = "#E74510";
        }
    }
}
