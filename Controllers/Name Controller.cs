using Microsoft.AspNetCore.Mvc;

namespace GitAssignment.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class NameController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { name = "Muhammad Bah", message= "Hi welcome to my test repo"});
        }
    }
}