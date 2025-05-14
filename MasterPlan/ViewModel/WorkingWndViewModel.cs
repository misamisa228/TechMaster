using MasterPlan.ViewModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterPlan.ViewModel
{
    internal class WorkingWndViewModel : BaseViewModel
    {
        private string _workingWndTitle = "Список заказов";
        public string WorkingWndTitle
        {
            get { return _workingWndTitle; }
            set { Set(ref _workingWndTitle, value);}
        }
    }
}
