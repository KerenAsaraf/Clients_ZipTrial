using Clients.Data;
using Clients.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clients.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        [HttpGet]
        public async Task<IEnumerable<Company>> Get()
        {
            return await Company_Dal.GetAll();
        }

        // POST api/<CompanysController>// Create / Add
        [HttpPost]
        public async Task Post([FromBody] Company curCompany)
        {
            await Company_Dal.Insert(curCompany);
        }


        // UPDATE api/<CompanysController>/5 // Update
        [HttpPut("{id}")]
        public async Task Put(int id, [FromBody] Company curCompany)
        {
            await Company_Dal.Update(id, curCompany);
        }


        // DELETE api/<CompanysController>/5 // Delete

        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            await Company_Dal.Delete(id);
        }


    }
}
