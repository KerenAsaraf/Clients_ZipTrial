using Clients.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Data
{
    public class Company_Dal
    {
        const string TABLE_NAME = "Table_Company";
        public static async Task<IEnumerable<Company>> GetAll()
        {
            // The SQL query to select all Companys
            string sql = $"SELECT * FROM {TABLE_NAME}";
            // Execute the query and retrieve the data - using the Dal class
            var Cities = await Dal.QuerySql<Company>(sql);
            // Return the list of cities
            return Cities;
        }

        public static async Task Insert(Company curCompany)
        {
            string sql = $"INSERT INTO {TABLE_NAME} (Name) VALUES (@Name)";
            await Dal.ExecuteSql(sql, new { curCompany.Name }); 

        }

        //public static async Task Update(int id, Company curCompany)
        //{
        //    string sql =  $"UPDATE {TABLE_NAME} SET Name=@Name WHERE Id=@Id";
        //    await Dal.ExecuteSql(sql, new { curCompany.Name });

        //}

        public static async Task Update(int id, Company curCompany)
        {
            string sql = $"UPDATE {TABLE_NAME} SET Name=@Name WHERE Id=@Id";
            // הוספתי את Id = id כדי שהשאילתה תדע על מי לעבוד
            await Dal.ExecuteSql(sql, new { Id = id, Name = curCompany.Name });
        }

        public static async Task Delete(int id)
        {
            string sql = $"DELETE FROM  {TABLE_NAME} WHERE Id = @Id";
            await Dal.ExecuteSql(sql, new { Id = id });
        }

    }
}
