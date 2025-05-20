using MasterPlan.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace MasterPlan.Infrastructure.Services
{
    public class FrameNavigationService
    {
        private Frame frame { get; set; }

        public void Initialize(Frame frame)
        {
            this.frame = frame;
        }
        public void NavigateTo(Page pg)
        {
            frame.Navigate(pg);
        }
        public void NavigateGoBack()
        {
            frame.GoBack();
        }
        public object GetContent()
        {
            return frame.Content;
        }
    }
}
