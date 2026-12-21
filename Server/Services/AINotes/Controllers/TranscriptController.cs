
using Microsoft.AspNetCore.Mvc;

namespace AINotes.Controllers;

[ApiController]
[Route("api/scribe/encounters/{id}/transcript")]
public class TranscriptController : ControllerBase
{
    [HttpGet]
    public IActionResult GetTranscript(string id)
    {
        return StatusCode(501, new
        {
            Message = "Transcript retrieval will be implemented next.",
            EncounterId = id
        });
    }
}
