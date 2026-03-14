using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clients.Model;

namespace Clients.Data
{
    public class Client_Dal

    {
        const string TABLE_NAME = "Table_Clients";
        public static async Task<IEnumerable<Client>> GetAll()
        {
            string sql = $@"SELECT {TABLE_NAME}.Id, {TABLE_NAME}.FirstName, {TABLE_NAME}.LastName, {TABLE_NAME}.BirthYear,{TABLE_NAME}.Email,
            Table_City.Id, Table_City.Name
            FROM {TABLE_NAME}
            INNER JOIN Table_City ON {TABLE_NAME}.City = Table_City.Id";

            // Execute the query and retrieve the data - using the Dal class
            var clients = await Dal.QuerySql<Client>(
            sql,
            new Type[] { typeof(Client), typeof(City) },
            objects =>
            {
                var client = (Client)objects[0];
                var city = (City)objects[1];
                client.City = city;
                return client;
            },
            splitOn: "Id"
            );
            // Return the list of clients
            return clients;
        }


        public static async Task Insert(Client curClient)
       {
            string sql = $"INSERT INTO {TABLE_NAME} (FirstName, LastName, BirthYear, Email,City) VALUES (@FirstName, @LastName, @BirthYear, @Email, @CityId)";
            object parameters = new { curClient.FirstName, curClient.LastName, curClient.BirthYear, curClient.Email,CityId = curClient.City?.Id };

            await Dal.ExecuteSql(sql, parameters);

       }

        public static async Task Update(int id, Client curClient)
        {
            string sql = $"UPDATE {TABLE_NAME} SET FirstName = @FirstName, LastName = @LastName, BirthYear = @BirthYear, Email= @Email , City= @CityId WHERE Id = @Id";

            object parameters = new { curClient.FirstName, curClient.LastName, curClient.BirthYear, curClient.Email, CityId = curClient.City?.Id, id };

            await Dal.ExecuteSql(sql, parameters);
        }

        public static async Task Delete(int id)
        {
            string sql = $"DELETE FROM {TABLE_NAME} WHERE Id = @Id";
            await Dal.ExecuteSql(sql, new { Id = id });
        }
    }
}
