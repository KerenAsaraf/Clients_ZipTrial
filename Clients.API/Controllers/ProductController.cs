using Clients.Data;
using Clients.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Products.Model;


namespace Clients.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpGet]
        public async Task<IEnumerable<Product>> Get()
        {
            return await Product_Dal.GetAll();
        }

        // POST api/<ProductsController>// Create / Add
        [HttpPost]
        public async Task Post([FromBody] Product curProduct)
        {
            await Product_Dal.Insert(curProduct);
        }


        // UPDATE api/<ProductsController>/5 // Update
        [HttpPut("{id}")]
        public async Task Put(int id, [FromBody] Product curProduct)
        {
            await Product_Dal.Update(id, curProduct);
        }


        // DELETE api/<ProductsController>/5 // Delete

        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            await Product_Dal.Delete(id);
        }


    }
}
