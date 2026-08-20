using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Tobacoo.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class DashboardController : ControllerBase
    {
        // Static list of dashboard users
        private static readonly List<DashboardUser> Users = new List<DashboardUser>
        {
            new DashboardUser
            {
                Name = "John Doe",
                Username = "johndoe",
                Company = "Acme Corp",
                Address = "123 Main St, Cityville",
                ContactNo = "123-456-7890"
            },
            new DashboardUser
            {
                Name = "Jane Smith",
                Username = "janesmith",
                Company = "Globex Inc",
                Address = "456 Elm St, Townsville",
                ContactNo = "987-654-3210"
            }
        };


        [HttpGet]
        public ActionResult<IEnumerable<DashboardUser>> Get()
        {
            return Ok(Users);
        }
    }

    public class DashboardUser
    {
        public string Name { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string ContactNo { get; set; } = string.Empty;
    }
}
