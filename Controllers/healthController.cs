using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace collection_tracker_estradac.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class healthController : ControllerBase
    {
        [HttpGet]
        public IActionResult ApiCheck()
        {
            return Ok("Health check passed.");
        }
    }
}