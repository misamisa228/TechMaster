using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterPlan.Data
{
    internal static class WorkingDay
    {
        static private TimeSpan startWorkingDay = new TimeSpan(10,0,0);
        static public TimeSpan StartWorkingDay => startWorkingDay;

        static private TimeSpan endWorkingDay = new TimeSpan(22,0,0);
        static public TimeSpan EndWorkingDay => endWorkingDay;
    }
}
