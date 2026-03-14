using Clients.Data;
using Clients.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clients.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {
        [HttpGet]
        public async Task<IEnumerable<City>> Get()
        {
            return await City_Dal.GetAll();
        }

        // POST api/<CitysController>// Create / Add
        [HttpPost]
        public async Task Post([FromBody] City curCity)
        {
            await City_Dal.Insert(curCity);
        }


        // UPDATE api/<CitysController>/5 // Update
        [HttpPut("{id}")]
        public async Task Put(int id, [FromBody] City curCity)
        {
            await City_Dal.Update(id, curCity);
        }


        // DELETE api/<CitysController>/5 // Delete

        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            await City_Dal.Delete(id);
        }


    }
}
