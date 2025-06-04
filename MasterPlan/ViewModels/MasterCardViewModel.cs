using MasterPlan.Infrastructure.Commands;
using MasterPlan.Infrastructure.Services;
using MasterPlan.Models;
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
        private Employee master { get; set; }
        private int employmentValue { get; set; }
        private Employment employment { get; set; }
        public int ID { get; }
        public int EmploymentValue { get { return employmentValue; } }
        public Employment Employment { get { return employment; } }
        public string FullName
        {
            get
            {
                return $"{master.Person.Surname} {master.Person.FirstName.First()}.{master.Person.Patronymic.First()}.";
            }
        }

        public MasterCardViewModel(Employee master)
        {
            this.master = master;
            ID = master.ID;
            MasterEmployment masterEmployment = new MasterEmployment(master);
            employmentValue = masterEmployment.EmployentValue;
            employment = new Employment(EmploymentValue);
        }
    }
}
