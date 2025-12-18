using HotChocolate.Subscriptions;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Hosting;
using Stot_company.DataAss.DAO;
using Stot_company.DataAss.Entity;
using System.Security.Claims;


namespace Stot_company.DataAss.Data
{
    public class Mutation
    {

        public async Task<Client> CreateClient([Service] ClientRepositiry clientRepositiry, [Service] ITopicEventSender eventSender, string depName, string lastName, DateTime dateTime, string email, decimal payment, int age, int passport, string sex, int id)
        {
            var dep = new Client
            { 
                Name_Client = depName,
                Last_name_Client = lastName,
                Email = email,
                Age = age,
                Passport = passport,
                Sex = sex,
                ArrearsClient = dateTime,
                Payment = payment,
                IdClient = id
                
            };
            var createDep = await clientRepositiry.CreateClient(dep);
            await eventSender.SendAsync("ClientCreated", createDep);
            return createDep;
        }

        public async Task<Order> CreateWithClientId([Service] OrderRepository orderRepository, [Service] ITopicEventSender eventSender, string name_Order, int price,int ClnId, DateTime dataOrder, int id)
        { 
            Order ord = new Order
            {
                IdOrder = id,
                Name_Order = name_Order,
                Price = price,
                Date_Order = dataOrder,
                IdClient = ClnId
            };
            var createOrd = await orderRepository.CreateOrder(ord);
            return createOrd;
        }
        public async Task<Order> CreateWithClientName([Service] OrderRepository orderRepository, [Service] ITopicEventSender eventSender, string name_Order, int price, string clnName, DateTime dataOrder, int id)
        {
            Order ord = new Order
            {
                IdOrder = id,
                Name_Order = name_Order,
                Price = price,
                Date_Order = dataOrder,
                Client = new Client { Name_Client = clnName}
            };
            var createOrd = await orderRepository.CreateOrder(ord);
            return createOrd;
        }

        public async Task<Order> CreateOrder([Service] OrderRepository orderRepository, [Service] ITopicEventSender eventSender, string name_Order, int price, int ClnId, DateTime dataOrder, int id)
        {
            var dep = new Order
            {
                IdOrder = id,
                Name_Order = name_Order,
                Price = price,
                Date_Order = dataOrder,
                IdClient = ClnId
            };
            var createDep = await orderRepository.CreateOrder(dep);
            await eventSender.SendAsync("OrderCreated", createDep);
            return createDep;
        }

        public async Task<Const_Comp> CreateWithOrderId([Service] Const_CompRepository const_CompRepository, [Service] ITopicEventSender eventSender, int id, string name_Const, string location,int quantity_Worker, string wk_price, int ordId)
        {
            Const_Comp cnst = new Const_Comp
            {
                IdComp = id,
               Name_Comp = name_Const,
               Location = location,
               Quantity_Worker = quantity_Worker,
               Work_Price = wk_price,
               IdOrder = ordId
            };
            var createOrd = await const_CompRepository.CreateConst_Comp(cnst);
            return createOrd;
        }
        public async Task<Const_Comp> CreateWithOrderName([Service] Const_CompRepository const_CompRepository, [Service] ITopicEventSender eventSender, int id, string name_Const, string wk_price,  string  location, int quantity_Worker, int ordName)
        {
            Const_Comp cnst = new Const_Comp
            {
                IdComp = id,
                Name_Comp = name_Const,
                Location = location,
                Quantity_Worker = quantity_Worker,
                Work_Price = wk_price,
                Order = new Order { IdOrder = ordName }
            };
            var createOrd = await const_CompRepository.CreateConst_Comp(cnst);
            return createOrd;
        }
        public async Task<Const_Comp> CreateConst_Comp([Service] Const_CompRepository const_CompRepository, [Service] ITopicEventSender eventSender, int id, string wk_price, string name_Const, string location, int quantity_Worker, int ordId)
        {
            var dep = new Const_Comp 
            {
                IdComp = id,
                Name_Comp = name_Const,
                Location = location,
                Quantity_Worker = quantity_Worker,
                Work_Price = wk_price,
                IdOrder = ordId
            };
            var createDep = await const_CompRepository.CreateConst_Comp(dep);
            await eventSender.SendAsync("Const_CompCreated", createDep);
            return createDep;
        }

        public async Task<Worker> CreateWithConst_CompId([Service] WorkerRepository workerRepository, [Service] ITopicEventSender eventSender, int id, string name_Const, string last_Name_Worker, string post, int wrkId)
        {
            Worker wrk = new Worker
            {
               IdWorker = id,
               Name_Worker = name_Const,
               Last_Name_Worker = last_Name_Worker,
               Post = post,
               IdComp = wrkId
            };
            var createOrd = await workerRepository.CreateWorker(wrk);
            return createOrd;
        }
        public async Task<Worker> CreateWithOrderName([Service] WorkerRepository workerRepository, [Service] ITopicEventSender eventSender, int id, string name_Const, string last_Name_Worker, string post, int wrkId)
        {
            Worker wrk = new Worker
            {
                IdWorker = id,
                Name_Worker = name_Const,
                Last_Name_Worker = last_Name_Worker,
                Post = post,
                Const_Comp = new Const_Comp { IdComp = wrkId }
            };
            var createOrd = await workerRepository.CreateWorker(wrk);
            return createOrd;
        }
        public async Task<Worker> CreateWorker([Service] WorkerRepository workerRepository, [Service] ITopicEventSender eventSender, int id, string name_Const, string last_Name_Worker, string post, int wrkId)
        {
            var dep = new Worker
            {
                IdWorker = id,
                Name_Worker = name_Const,
                Last_Name_Worker = last_Name_Worker,
                Post = post,
                IdComp = wrkId
            };
            var createDep = await workerRepository.CreateWorker(dep);
            await eventSender.SendAsync("WorkerCreated", createDep);
            return createDep;
        }
    }
}
