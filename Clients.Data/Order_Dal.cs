using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clients.Model;

namespace Clients.Data
{
    public class Order_Dal

    {
        const string TABLE_NAME = "Table_Order";
        public static async Task<IEnumerable<Order>> GetAll()
        {
            string sql = $@"
                        SELECT {TABLE_NAME}.[Id], {TABLE_NAME}.[Date], {TABLE_NAME}.[Note],
                            Table_Clients.[Id], Table_Clients.[FirstName], Table_Clients.[LastName], Table_Clients.[BirthYear],Table_Clients.[Email],
                            Table_City.[Id], Table_City.[Name]
                        FROM {TABLE_NAME}
                        INNER JOIN Table_Clients ON {TABLE_NAME}.[Client] = Table_Clients.[Id]
                        INNER JOIN Table_City ON Table_Clients.[City] = Table_City.[Id]";


            // Execute the query with explicit splitOn using the correct aliases
            var orders = await Dal.QuerySql<Order>(
                  sql,
                  new Type[] { typeof(Order), typeof(Client), typeof(City) },
                  objects =>
                  {
                      var order = (Order)objects[0];
                      var client = (Client)objects[1];
                      var city = (City)objects[2];

                      client.City = city;
                      order.Client = client;

                      return order;
                  },
                  splitOn: "Id"
              );

            return orders;
        }


        public static async Task Insert(Order curOrder)
        {
            string sql = $"INSERT INTO {TABLE_NAME} (Date, Client, Note) VALUES (@Date, @ClientId, @Note)";
            object parameters = new { curOrder.Date,  ClientId = curOrder.Client?.Id, curOrder.Note };

            await Dal.ExecuteSql(sql, parameters);
        }


        public static async Task Update(int id, Order curOrder)
        {
            string sql = $@" UPDATE {TABLE_NAME} SET Date = @Date, Client = @ClientId, Note = @Note WHERE Id = @Id";

            var parameters = new
            {
                curOrder.Date,
                ClientId = curOrder.Client?.Id,
                curOrder.Note,
                Id = id
            };

            await Dal.ExecuteSql(sql, parameters);
        }
        public static async Task Delete(int id)
        {
            string sql = $"DELETE FROM {TABLE_NAME} WHERE Id = @Id";
            await Dal.ExecuteSql(sql, new { Id = id });
        }

        public static async Task<Order> GetOrderWithMaxId()
        {
            IEnumerable<Order> orders = await GetAll();
            return orders.MaxBy(order => order.Id);

        }

    }
}
