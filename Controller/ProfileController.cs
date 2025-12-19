using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/profile")]
public class ProfileController : ControllerBase
{
    private readonly MongoProfileService _service;

    public ProfileController(MongoProfileService service)
    {
        _service = service;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload([FromForm] IFormFile file, [FromForm] string userId)
    {
        if (file == null || file.Length == 0)
            return BadRequest();

        using var ms = new MemoryStream();
        await file.CopyToAsync(ms);

        var contentType = string.IsNullOrWhiteSpace(file.ContentType)
            ? "image/jpeg"
            : file.ContentType;

        await _service.SaveProfileImage(userId, ms.ToArray(), contentType);

                return Ok();
            }

   [HttpGet("{userId}")]
public async Task<IActionResult> Get(string userId)
{
    var img = await _service.GetProfileImage(userId);
    if (img == null) 
        return NotFound();

    var contentType = string.IsNullOrWhiteSpace(img.ContentType)
        ? "image/jpeg"
        : img.ContentType;

    return File(img.ImageBytes, contentType);
}

}
