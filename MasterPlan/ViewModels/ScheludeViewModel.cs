using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterPlan.ViewModels
{
    internal class ScheludeViewModel : Base.BaseViewModel
    {
        private  ObservableCollection<Models.Employee> mastersList { get; set; }
        public ObservableCollection<MasterCardViewModel> MastersCardList { get; }
        private Infrastructure.Services.EFDataService EFDataService { get; }
        public ScheludeViewModel()
        {
            EFDataService = new Infrastructure.Services.EFDataService();
            mastersList = EFDataService.GetMasters();
            MastersCardList = new ObservableCollection<MasterCardViewModel>();
            LoadMasters();
        }
        private void LoadMasters()
        {
            foreach (Models.Employee master in mastersList)
            {
                MasterCardViewModel masterCardViewModel = new MasterCardViewModel(master);
                MastersCardList.Add(masterCardViewModel);
            }
        }

    }
}
