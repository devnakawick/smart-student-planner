using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetTasks()
        {
            var tasks = new List<string>
            {
                "Learn Angular",
                "Learn .NET",
                "Build Full Stack Project"
            };

            return Ok(tasks);
        }
    }
}