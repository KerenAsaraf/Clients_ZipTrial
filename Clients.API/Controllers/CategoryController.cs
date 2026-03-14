using Clients.Data;
using Clients.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clients.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        [HttpGet]
        public async Task<IEnumerable<Category>> Get()
        {
            return await Category_Dal.GetAll();
        }

        // POST api/<CategorysController>// Create / Add
        [HttpPost]
        public async Task Post([FromBody] Category curCategory)
        {
            await Category_Dal.Insert(curCategory);
        }


        // UPDATE api/<CategorysController>/5 // Update
        [HttpPut("{id}")]
        public async Task Put(int id, [FromBody] Category curCategory)
        {
            await Category_Dal.Update(id, curCategory);
        }


        // DELETE api/<CategorysController>/5 // Delete

        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            await Category_Dal.Delete(id);
        }


    }
}
