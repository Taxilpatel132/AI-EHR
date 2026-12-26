using AudioTranscription.Services;
using Microsoft.AspNetCore.Mvc;

namespace AudioTranscription.Controllers;

[ApiController]
[Route("api/scribe/encounters/{encounterId:guid}")]
public sealed class ScribeController(IScribeService scribeService) : ControllerBase
{
    [HttpPost("audio")]
    [ProducesResponseType(StatusCodes.Status501NotImplemented)]
    public async Task<IActionResult> UploadAudio(
        [FromRoute] Guid encounterId,
        CancellationToken cancellationToken)
    {
        await scribeService.UploadAudioAsync(encounterId, cancellationToken);
        return StatusCode(StatusCodes.Status501NotImplemented);
    }

    [HttpPost("finish")]
    [ProducesResponseType(StatusCodes.Status501NotImplemented)]
    public async Task<IActionResult> FinishEncounter(
        [FromRoute] Guid encounterId,
        CancellationToken cancellationToken)
    {
        await scribeService.FinishEncounterAsync(encounterId, cancellationToken);
        return StatusCode(StatusCodes.Status501NotImplemented);
    }

    [HttpGet("audio")]
    [ProducesResponseType(StatusCodes.Status501NotImplemented)]
    public async Task<IActionResult> GetAudio(
        [FromRoute] Guid encounterId,
        CancellationToken cancellationToken)
    {
        await scribeService.GetAudioAsync(encounterId, cancellationToken);
        return StatusCode(StatusCodes.Status501NotImplemented);
    }

    [HttpDelete("audio")]
    [ProducesResponseType(StatusCodes.Status501NotImplemented)]
    public async Task<IActionResult> DeleteAudio(
        [FromRoute] Guid encounterId,
        CancellationToken cancellationToken)
    {
        await scribeService.DeleteAudioAsync(encounterId, cancellationToken);
        return StatusCode(StatusCodes.Status501NotImplemented);
    }

    [HttpGet("transcript")]
    [ProducesResponseType(StatusCodes.Status501NotImplemented)]
    public async Task<IActionResult> GetTranscript(
        [FromRoute] Guid encounterId,
        CancellationToken cancellationToken)
    {
        await scribeService.GetTranscriptAsync(encounterId, cancellationToken);
        return StatusCode(StatusCodes.Status501NotImplemented);
    }
}
