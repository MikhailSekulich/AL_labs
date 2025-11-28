using Microsoft.AspNetCore.Mvc;
using NorthWind_Data.Models;

namespace WebApi_server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TerritoriesController : ControllerBase
    {
        [HttpGet]
        public IList<Territory> Get()
        {
            using (NorthwindContext db = new NorthwindContext())
            {
                return db.Territories.ToList();
            }
        }
        [HttpPost]
        public void Post(Territory t)
        {
            using (NorthwindContext db = new NorthwindContext())
            {
                db.Territories.Add(t);
                db.SaveChanges();
            }
        }
    }
}
