using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pulse.Application.DTOs.Uploads;
using Pulse.Application.Interfaces;

namespace Pulse.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UploadController : ControllerBase
    {
        private readonly IUploadService _uploadService;

        public UploadController(IUploadService uploadService)
        {
            _uploadService = uploadService;
        }

        [HttpPost("image")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Please select an image.");

            var imageUrl = await _uploadService.UploadImageAsync(file);

            return Ok(new UploadResponse
            {
                ImageUrl = imageUrl
            });
        }
    }
}
