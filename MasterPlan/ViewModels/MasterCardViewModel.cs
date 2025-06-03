using MasterPlan.Infrastructure.Commands;
using MasterPlan.Infrastructure.Services;
using MasterPlan.View.Pgs;
using MasterPlan.View.Wnds;
using MasterPlan.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Navigation;

namespace MasterPlan.ViewModels
{
    internal class MasterCardViewModel : BaseViewModel
    {
        private Models.Employee master { get; set; }
        public string FullName
        {
            get
            {
                return master.Person.Surname + master.Person.FirstName + master.Person.Patronymic;
            }
        }

        public MasterCardViewModel(Models.Employee master)
        {
            this.master = master;
        }
    }
}
