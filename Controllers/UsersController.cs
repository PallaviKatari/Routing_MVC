using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using System;
using System.ComponentModel;

namespace Routing_MVC.Controllers
{
    //MVC does not have route groups like Minimal API,
    //but Areas are the official way to group controllers under a shared route prefix.
    //✔ The Area attribute makes a “group”
    //✔ All routes inside this controller share the prefix:

    [Area("ApiGroup")]                                   // Group name
    [Route("api/[area]/[controller]")]                   // Group prefix
    public class UsersController : Controller
    {
        [HttpGet]                                        // GET api/ApiGroup/users
        public IActionResult GetAll()
            => Json(new[] { "Alice", "Bob", "Charlie" });

        [HttpGet("{id}")]                                // GET api/ApiGroup/users/2
        public IActionResult GetById(int id)
            => Json(new { Id = id, Name = "Alice" });
    }
}
