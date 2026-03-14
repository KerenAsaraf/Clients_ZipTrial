using Clients.Model;
using Products.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Data
{
    public class Product_Dal
    {
        const string TABLE_NAME = "Table_Product";

        public static async Task<IEnumerable<Product>> GetAll()
        {
            string sql = $@"SELECT {TABLE_NAME}.Id, {TABLE_NAME}.Name, {TABLE_NAME}.Description,
                {TABLE_NAME}.Price,{TABLE_NAME}.Picture,
                Table_Category.Id, Table_Category.Name,
                Table_Company.Id, Table_Company.Name
                FROM {TABLE_NAME}
                INNER JOIN Table_Category ON {TABLE_NAME}.Category = Table_Category.Id
                INNER JOIN Table_Company ON {TABLE_NAME}.Company = Table_Company.Id";

            var products = await Dal.QuerySql<Product>(
                sql,
                new Type[] { typeof(Product), typeof(Category), typeof(Company) },
                objects =>
                {
                    var product = (Product)objects[0];
                    var category = (Category)objects[1];
                    var company = (Company)objects[2];
                    product.Category = category;
                    product.Company = company;
                    return product;
                },
                splitOn: "Id"
            );
            return products;
        }

        public static async Task Insert(Product curProduct)
        {
            // תיקון: שימוש בשמות העמודות המדויקים מה-SQL שלך (Category ו-Company)
            string sql = $"INSERT INTO {TABLE_NAME} (Name,Description, Price, Picture, Category, Company) VALUES (@Name, @Description, @Price, @Picture, @CategoryId, @CompanyId)";

            object parameters = new
            {
                Name = curProduct.Name,
                CategoryId = curProduct.Category?.Id,
                CompanyId = curProduct.Company?.Id,
                Price = curProduct.Price,
                Description = curProduct.Description,
                Picture= curProduct.Picture
            };
            await Dal.ExecuteSql(sql, parameters);
        }

        public static async Task Update(int id, Product curProduct)
        {
            string sql = $"UPDATE {TABLE_NAME} SET Name = @Name, Description = @Description, Price = @Price, Picture = @Picture ,Category = @CategoryId, Company = @CompanyId WHERE Id = @Id";

            object parameters = new
            {
                Id = id,
                Name = curProduct.Name,
                CategoryId = curProduct.Category?.Id,
                CompanyId = curProduct.Company?.Id,
                Price = curProduct.Price,
                Description = curProduct.Description,
                Picture = curProduct.Picture

            };
            await Dal.ExecuteSql(sql, parameters);
        }

        public static async Task Delete(int id)
        {
            string sql = $"DELETE FROM {TABLE_NAME} WHERE Id = @Id";
            await Dal.ExecuteSql(sql, new { Id = id });
        }
    }
}