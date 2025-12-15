using Stot_company.DataAss.Entity;
using Microsoft.EntityFrameworkCore;


namespace Stot_company.DataAss.DAO
{
    public class WorkerRepository
    {
        private readonly Stotcomp _stotcomp;
        public WorkerRepository(Stotcomp stotcomp)
        {
            _stotcomp = stotcomp;
        }

        public List<Worker> GetAllClientonly()
        {
            return _stotcomp.Workers.ToList();
        }

        public Worker GetConst_CompById(int id)
        {
            var worker = _stotcomp.Workers.Include(q => q.Const_Comp).Where(q => q.IdWorker == id).FirstOrDefault();
            if (worker != null) return worker;
            return worker!;
        }

        public async Task<Worker> CreateWorker(Worker worker)
        {
            await _stotcomp.Workers.AddAsync(worker);
            await _stotcomp.SaveChangesAsync();
            return worker;
        }
    }
}
