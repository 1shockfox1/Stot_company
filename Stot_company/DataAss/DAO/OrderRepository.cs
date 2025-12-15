using Stot_company.DataAss.Entity;
using Microsoft.EntityFrameworkCore;


namespace Stot_company.DataAss.DAO
{
    public class OrderRepository
    {
        private readonly Stotcomp _stotcomp;
        public OrderRepository(Stotcomp stotcomp)
        {
            _stotcomp = stotcomp;
        }

        public List<Order> GetAllClientonly()
        {
            return _stotcomp.Orders.ToList();

        }

        public List<Order> GetOrderByClientId(int id)
        {
            var order = _stotcomp.Orders.Include(q =>q.Client).Where(q=>q.IdClient==id).ToList();
            if(order != null) return order;
            return order!;
        }

        public List<Order> GetAllClientWithOrder()
        {
            return _stotcomp.Orders.Include(q => q.Const_Comps).ToList();
        }

        public async Task<Order> CreateOrder(Order order)
        {
            await _stotcomp.Orders.AddAsync(order);
            await _stotcomp.SaveChangesAsync();
            return order;
        }

        public List<Order> GetAllOrdersDefiniteConst_Comp(DateOnly start, DateOnly end)
        {
            return _stotcomp.Orders.Include(q=>q.Date_Order).ToList();
        }
    }
}
