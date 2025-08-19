using Microsoft.AspNetCore.Mvc;

namespace MoneyManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MediaController : ControllerBase
    {
        [HttpGet("video")]
        public IActionResult GetVideo()
        {
            var videoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "resources", "finance.mp4");

            if (!System.IO.File.Exists(videoPath))
                return NotFound("Video not found.");

            var stream = new FileStream(videoPath, FileMode.Open, FileAccess.Read);
            return File(stream, "video/mp4", enableRangeProcessing: true); // smooth streaming
        }
    }
}
