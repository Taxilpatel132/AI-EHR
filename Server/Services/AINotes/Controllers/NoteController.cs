
using Microsoft.AspNetCore.Mvc;

namespace AINotes.Controllers;

[ApiController]
[Route("api/scribe/encounters/{id}/note")]
public class NoteController : ControllerBase
{
    [HttpGet]
    public IActionResult GetNote(string id)
    {
        return StatusCode(501, new
        {
            Message = "Note retrieval and generation will be implemented next.",
            EncounterId = id
        });
    }
}
