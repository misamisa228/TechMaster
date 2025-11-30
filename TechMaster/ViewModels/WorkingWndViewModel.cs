using TechMaster.Infrastructure.Commands;
using TechMaster.Infrastructure.Services;
using TechMaster.Models;
using TechMaster.ViewModels.Base;
using TechMaster.Views.Pgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;

namespace TechMaster.ViewModels
{
    internal class WorkingWndViewModel : BaseViewModel
    {
        private Employee manager;
        public string ManagerInicial
        {
            get { return $"{manager.Person.Surname} {manager.Person.FirstName.First()}.{manager.Person.Patronymic.First()}."; }
        }


        private string _workingWndTitle;
        public string WorkingWndTitle
        {
            get { return _workingWndTitle; }
            set { Set(ref _workingWndTitle, value);}
        }
        private EmploymentManagementPg EmploymentManagementPg { get; set; }

        public RelatedCommand OpenEmploymentManagementPgCommand { get; }

        private void OnOpenEmploymentManagementPgCommandExecuted(object p)
        {
                EmploymentManagementPg = new EmploymentManagementPg();
            if (FrameNavigationService.Frame.Content == EmploymentManagementPg)
                return;
            WorkingWndTitle = EmploymentManagementPg.Title;
            FrameNavigationService.NavigateTo(EmploymentManagementPg);
        }

        public WorkingWndViewModel()
        {
            manager = new EFDataService().GetManagers().First();
            Manager.workingWnd = this;
            EmploymentManagementPg = new EmploymentManagementPg();
            WorkingWndTitle = EmploymentManagementPg.Title;
            FrameNavigationService.Frame.Navigate(EmploymentManagementPg);
            OpenEmploymentManagementPgCommand = new RelatedCommand(OnOpenEmploymentManagementPgCommandExecuted);
        }
    }
}
