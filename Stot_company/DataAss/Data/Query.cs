using Stot_company.DataAss.DAO;
using Stot_company.DataAss.Entity;
using HotChocolate.Subscriptions;

namespace Stot_company.DataAss.Data
{
    public class Query
    {
        public List<Client> AllEmployeeOnly([Service] ClientRepositiry employeeRepository) => employeeRepository.GetAllClientonly();
        public List<Order> AllOrderByClientId([Service] OrderRepository orderRepository, [Service] ITopicEventSender eventSender, int id) => orderRepository.GetOrderByClientId(id);


        public List<Const_Comp> AllConst_CompandAllWorker([Service] Const_CompRepository const_CompRepository) => const_CompRepository.AllConst_CompandAllWorker();

        public List<Order> AllOrderByComp([Service] OrderRepository orderRepository, DateOnly start, DateOnly end) => orderRepository.GetAllOrdersDefiniteConst_Comp(start, end);
    }
}
