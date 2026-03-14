using Clients.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Data
{
    public class City_Dal
    {
        const string TABLE_NAME = "Table_City";
        public static async Task<IEnumerable<City>> GetAll()
        {
            // The SQL query to select all citys
            string sql = $"SELECT * FROM {TABLE_NAME}";
            // Execute the query and retrieve the data - using the Dal class
            var Cities = await Dal.QuerySql<City>(sql);
            // Return the list of cities
            return Cities;
        }

        public static async Task Insert(City curCity)
        {
            string sql = $"INSERT INTO {TABLE_NAME} (Name) VALUES (@Name)";
            await Dal.ExecuteSql(sql, new { curCity.Name }); 

        }

        public static async Task Update(int id, City curCity)
        {
            string sql = $"UPDATE {TABLE_NAME} SET Name=@Name WHERE Id=@Id";
            await Dal.ExecuteSql(sql, new { curCity.Name, Id = id });
        }

        public static async Task Delete(int id)
        {
            string sql = $"DELETE FROM  {TABLE_NAME} WHERE Id = @Id";
            await Dal.ExecuteSql(sql, new { Id = id });
        }

    }
}
