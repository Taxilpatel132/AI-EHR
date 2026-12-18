using Microsoft.AspNetCore.Mvc;

namespace AI.EHR.Documents.Controllers
{
    [ApiController]
    [Route("api/documents")]
    public class DocumentController : Controller
    {
        [HttpGet("health")]
        public IActionResult Index()
        {
            return Ok(new
            {
                Module= "Documents",
                Service= "Document Service",
                Status= "Reachable"
            });
        }
    }
}
