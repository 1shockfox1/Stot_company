using Faker;
using Stot_company.DataAss.Entity;
using System.ComponentModel.DataAnnotations;

namespace Stot_company.DataAss.Data
{
    public static class DataSeeder
    {
        public static void SeedData(GgContext stotcomp)
        {
            if(!stotcomp.Clients.Any())
            {
                for(int i = 0; i<5; i++)
                {
                    var dep = new Client
                    {
                        Name_Client = Lorem.Sentence(),
                        Last_name_Client = Lorem.Sentence(),
                        Email = Faker.Internet.Email(),
                        Age = new Random().Next(18,80),
                        Passport = new Random().Next(100000, 999999),
                        Payment = new Random().Next(10,10000),
                        ArrearsClient = DateTime.Now,
                        Sex = Lorem.Sentence()
                    };
                    stotcomp.Clients.Add(dep);
                    for (int j = 0; j < 5; j++)
                    {
                        var ord = new Order
                        {
                            Name_Order = Name.FullName(),
                            Date_Order = DateTime.Now,
                            Price = new Random().Next(1000, 2232)
                        };
                        stotcomp.Orders.Add(ord);
                        for (int k = 0; k < 5; k++)
                        {
                            var cnst = new Const_Comp
                            {
                                Name_Comp = Name.FullName(),
                                Location = Lorem.Sentence(),
                                Quantity_Worker = new Random().Next(10, 1111),
                                Work_Price = new Random().Next(10,19999).ToString()
                            };
                            stotcomp.Consts.Add(cnst);
                            for(int l = 0; l < 5; l++)
                            {
                                var wrk = new Worker
                                {
                                    Name_Worker = Name.FullName(),
                                    Last_Name_Worker = Name.FullName(),
                                    Post = Lorem.Sentence(),
                                    Const_Comp=cnst
                                };
                                stotcomp.Workers.Add(wrk);
                            }
                        }
                    }
                        
                }
            }
            stotcomp.SaveChanges();
        }
    }
}
