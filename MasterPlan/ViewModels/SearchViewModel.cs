using MasterPlan.Infrastructure.Commands;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations.Model;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterPlan.ViewModels
{
    internal class SearchViewModel : Base.BaseViewModel
    {
        public RelatedCommand TextChanged;
        public SearchViewModel()
        {
            TextChanged = new RelatedCommand(OnTextChangedExecuted);
        }
        private void OnTextChangedExecuted(object p)
        {

        }
    }
}
