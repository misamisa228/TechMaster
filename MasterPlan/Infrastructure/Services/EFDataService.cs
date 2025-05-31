using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterPlan.Infrastructure.Services
{
    public class EFDataService
    {
        private Models.MasterPlanDBEntities context;
        public EFDataService()
        {
            context = new Models.MasterPlanDBEntities();
        }
        public List<Models.Order> GetOrders()
        {
            return context.Order.ToList();
        }
        public async Task<List<Models.Employee>> GetMastersAsync()
        {
            return await context.Employee.Where(e => e.PositionID == 1).ToListAsync();
        }

    }
}
