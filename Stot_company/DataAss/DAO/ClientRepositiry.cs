using Stot_company.DataAss.Entity;
using Microsoft.EntityFrameworkCore;

namespace Stot_company.DataAss.DAO
{
    public class ClientRepositiry
    {
        
        private readonly Stotcomp _stotcomp;
        public ClientRepositiry(Stotcomp stotcomp)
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
    }
}
