using Clients.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Data
{
    public class Category_Dal
    {
        const string TABLE_NAME = "Table_Category";
        public static async Task<IEnumerable<Category>> GetAll()
        {
            // The SQL query to select all Categorys
            string sql = $"SELECT * FROM {TABLE_NAME}";
            // Execute the query and retrieve the data - using the Dal class
            var Cities = await Dal.QuerySql<Category>(sql);
            // Return the list of cities
            return Cities;
        }

        public static async Task Insert(Category curCategory)
        {
            string sql = $"INSERT INTO {TABLE_NAME} (Name) VALUES (@Name)";
            await Dal.ExecuteSql(sql, new { curCategory.Name }); 

        }


        public static async Task Update(int id, Category curCategory)
        {
            string sql = $"UPDATE {TABLE_NAME} SET Name=@Name WHERE Id=@Id";
            // כאן ודאי שכתוב Category ולא Company
            await Dal.ExecuteSql(sql, new { Id = id, Name = curCategory.Name });
        }
        public static async Task Delete(int id)
        {
            string sql = $"DELETE FROM  {TABLE_NAME} WHERE Id = @Id";
            await Dal.ExecuteSql(sql, new { Id = id });
        }

    }
}
