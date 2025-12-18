using Stot_company.DataAss.Entity;
using Microsoft.EntityFrameworkCore;

namespace Stot_company.DataAss.DAO
{
    public class ClientRepositiry
    {
        
        private readonly GgContext _stotcomp;
        public ClientRepositiry(GgContext stotcomp)
        {
            _stotcomp = stotcomp;
        }
            
        public List<Client> GetAllClientonly()
        {
            return _stotcomp.Clients.ToList();
        }

        public List<Client> GetAllClientWithOrder()
        {
            return _stotcomp.Clients.Include(q => q.Orders).ToList();
        }

        public async Task<Client> CreateClient(Client client)
        {
            await _stotcomp.Clients.AddAsync(client);
            await _stotcomp.SaveChangesAsync();
            return client;
        }

        public List<Client> ListPaymentClient()
        {
            return _stotcomp.Clients.Include(q => q.Payment).ToList();
        }

        public List<Client> ArrearsClient()
        {
            return _stotcomp.Clients.Include(q => q.ArrearsClient).ToList();
        }

    }
}
