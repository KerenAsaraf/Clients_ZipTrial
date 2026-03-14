using Clients.Model;
using Products.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Data
{
    public class OrderProduct_Dal
    {
        const string TABLE_NAME = "Table_OrderProduct";

        public static async Task<IEnumerable<OrderProduct>> GetAll()
        {
            string sql = $@" SELECT {TABLE_NAME}.[Order], {TABLE_NAME}.[Product], {TABLE_NAME}.[Quantity], {TABLE_NAME}.[Price],
            Table_Order.[Id], Table_Order.[Date], Table_Order.[Note], Table_Product.[Id], Table_Product.[Name], Table_Product.[Price]
            FROM {TABLE_NAME}
            INNER JOIN Table_Order ON {TABLE_NAME}.[Order] = Table_Order.[Id]
            INNER JOIN Table_Product 
            ON {TABLE_NAME}.[Product] = Table_Product.[Id]";

            var orderProducts = await Dal.QuerySql<OrderProduct>(
                sql,
                new Type[] { typeof(OrderProduct), typeof(Order), typeof(Product) },
                objects =>
                {
                    var orderProduct = (OrderProduct)objects[0];
                    var order = (Order)objects[1];
                    var product = (Product)objects[2];

                    orderProduct.Order = order;
                    orderProduct.Product = product;

                    return orderProduct;
                },
                splitOn: "Id"
            );

            return orderProducts;
        }

        public static async Task<IEnumerable<OrderProduct>> GetAll(int curOrderId)
        {
            string sql = $@"
               SELECT {TABLE_NAME}.[Id], {TABLE_NAME}.[Price], {TABLE_NAME}.[Quantity], 
                      Table_Order.[Id], Table_Order.[Date],
                      Table_Product.[Id], Table_Product.[Name], Table_Product.[Description], Table_Product.[Price], Table_Product.[Picture], 
                      Table_Category.[Id], Table_Category.[Name],
                      Table_Company.[Id], Table_Company.[Name]
               FROM {TABLE_NAME}
                   INNER JOIN Table_Order ON {TABLE_NAME}.[Order] = Table_Order.[Id] 
                   INNER JOIN Table_Product ON {TABLE_NAME}.[Product] = Table_Product.[Id]
                   INNER JOIN Table_Category ON Table_Product.[Category] = Table_Category.[Id] 
                   INNER JOIN Table_Company ON Table_Product.[Company] = Table_Company.[Id]
               WHERE {TABLE_NAME}.[Order] = {curOrderId}";

            // Execute the query and retrieve the data - using the Dal class
            var orderProducts = await Dal.QuerySql<OrderProduct>(
                    sql,
                    new Type[] { typeof(OrderProduct), typeof(Order), typeof(Product), typeof(Category), typeof(Company) },
                      objects =>
                      {
                          var orderProduct = (OrderProduct)objects[0];
                          var order = (Order)objects[1];
                          var product = (Product)objects[2];
                          var category = (Category)objects[3];
                          var company = (Company)objects[4];
                          orderProduct.Order = order;
                          orderProduct.Product = product;
                          product.Category = category;
                          product.Company = company;
                          return orderProduct;
                      },
                    splitOn: "Id"
            );
            // Return the list of orderProducts
            return orderProducts;
        }
        public static async Task Insert(OrderProduct curProduct)
        {
            // תיקון: שימוש בשמות העמודות המדויקים מה-SQL שלך (Category ו-Company)
            string sql = $"INSERT INTO {TABLE_NAME} ([Order],[Product], [Quantity], [Price]) " +
                $"VALUES (@OrderId, @ProductId ,@Quantity, @Price)";

            object parameters = new { OrderId = curProduct.Order?.Id, ProductId = curProduct.Product?.Id, curProduct.Quantity, curProduct.Price };
            await Dal.ExecuteSql(sql, parameters);
        }

        public static async Task Insert(List<OrderProduct> curOrderProducts)
        {
            foreach (OrderProduct curOrderProduct in curOrderProducts)
                await Insert(curOrderProduct);
        }

        public static async Task Delete(int curOrderId)
        {
            string sql = $"DELETE FROM {TABLE_NAME} WHERE {TABLE_NAME}.[Order] = @OrderId";
            await Dal.ExecuteSql(sql, new { OrderId = curOrderId });
        }

        public static async Task Update(List<OrderProduct> curOrderProducts)
        {
            Order curOrder = curOrderProducts[0].Order;
            await Delete(curOrder.Id);
            await Insert(curOrderProducts);
        }

    }
}
