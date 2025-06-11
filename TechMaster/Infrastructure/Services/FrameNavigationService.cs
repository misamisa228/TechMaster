using TechMaster.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace TechMaster.Infrastructure.Services
{
    internal class FrameNavigationService
    {
        public static Frame Frame { get; set; }
        private static Page previousPage;
        public static Page PreviousPage => previousPage;
        //public static void SetFrame(Frame setFrame)
        //{
        //    frame = setFrame;
        //}

        public static void NavigateTo(Page newPage)
        {
            Manager.workingWnd.WorkingWndTitle = newPage.Title;
            previousPage = Frame.Content as Page;
            Frame.Navigate(newPage);
        }
    }
}
