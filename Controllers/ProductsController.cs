using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Routing_MVC.Controllers
{
    //This is classic attribute routing.
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        //IActionResult is an interface used in controller actions to define the type of response returned to the client.
        //It provides flexibility by allowing the action to return various types of HTTP responses, such as JSON, views, files, or status codes.
        [HttpGet]  // GET api/products
        public IActionResult GetAll()
            => Ok(new[] { "Keyboard", "Mouse", "Monitor" });

        [HttpGet("{id}")]  // GET api/products/5
        public IActionResult Get(int id)
            => Ok(new { Id = id, Name = "Keyboard" });
    }
}
