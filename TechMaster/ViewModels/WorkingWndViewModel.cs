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
        private Employee _manager;
        private Views.Wnds.WorkingWnd _workingWnd;
        public string ManagerInicial
        {
            get { return $"{_manager.Person.Surname} {_manager.Person.FirstName.First()}.{_manager.Person.Patronymic.First()}."; }
        }


        private string _workingWndTitle;
        public string WorkingWndTitle
        {
            get { return _workingWndTitle; }
            set { Set(ref _workingWndTitle, value);}
        }
        private EmploymentManagementPg EmploymentManagementPg { get; set; }

        public RelatedCommand OpenEmploymentManagementPgCommand { get; }
        public RelatedCommand LogoutCommand { get; }

        private void OnOpenEmploymentManagementPgCommandExecuted(object p)
        {
                EmploymentManagementPg = new EmploymentManagementPg();
            if (FrameNavigationService.Frame.Content == EmploymentManagementPg)
                return;
            WorkingWndTitle = EmploymentManagementPg.Title;
            FrameNavigationService.NavigateTo(EmploymentManagementPg);
        }

        private void OnLogout(object p)
        {
            MessageBoxResult result = MessageBox.Show("Выйти из системы?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.No)
                return;
            Views.Wnds.AuthorizationWnd authorizationWnd = new Views.Wnds.AuthorizationWnd();
            authorizationWnd.Show();
            _workingWnd.Close();
        }

        public WorkingWndViewModel(Employee manager, Views.Wnds.WorkingWnd workingWnd)
        {
            _manager = manager;
            _workingWnd = workingWnd;
            Manager.workingWnd = this;
            EmploymentManagementPg = new EmploymentManagementPg();
            WorkingWndTitle = EmploymentManagementPg.Title;
            FrameNavigationService.Frame.Navigate(EmploymentManagementPg);
            OpenEmploymentManagementPgCommand = new RelatedCommand(OnOpenEmploymentManagementPgCommandExecuted);
            LogoutCommand = new RelatedCommand(OnLogout);   
        }
    }
}
