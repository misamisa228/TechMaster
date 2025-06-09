using MasterPlan.Infrastructure.Commands;
using MasterPlan.Infrastructure.Services;
using MasterPlan.Models;
using MasterPlan.ViewModels.Base;
using MasterPlan.Views.Pgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;

namespace MasterPlan.ViewModels
{
    internal class WorkingWndViewModel : BaseViewModel
    {
        private string _workingWndTitle = "Расписание";
        public string WorkingWndTitle
        {
            get { return _workingWndTitle; }
            set { Set(ref _workingWndTitle, value);}
        }
        private ScheludePg TimetablePg { get; set; }

        public RelatedCommand OpenScheludePgCommand { get; }

        private void OnOpenScheludePgCommandExecuted(object p)
        {
                TimetablePg = new ScheludePg();
            if (FrameNavigationService.Frame.Content == TimetablePg)
                return;

            FrameNavigationService.NavigateTo(TimetablePg);
        }

        public WorkingWndViewModel()
        {
            Manager.workingWnd = this;
            FrameNavigationService.Frame.Navigate(new ScheludePg());
            OpenScheludePgCommand = new RelatedCommand(OnOpenScheludePgCommandExecuted);
        }
    }
}
