using MasterPlan.Infrastructure.Commands;
using MasterPlan.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MasterPlan.ViewModels
{
    internal class WorkingWndViewModel : BaseViewModel
    {
        private string _workingWndTitle = "Список заказов";
        public string WorkingWndTitle
        {
            get { return _workingWndTitle; }
            set { Set(ref _workingWndTitle, value);}
        }

        public ICommand OpenMastersListPgCommand { get; }

        private bool CanOpenMastersListPgCommandExecute(object p) => true;
        private void OnOpenMastersListPgCommandExecuted(object p)
        {
            Infrastructure.Services.FrameNavigationService.NavigationService.Navigate(new View.Pgs.MastersListPg());
        }

        public WorkingWndViewModel()
        {
            OpenMastersListPgCommand = new RelatedCommand(OnOpenMastersListPgCommandExecuted, CanOpenMastersListPgCommandExecute);
        }
    }
}
