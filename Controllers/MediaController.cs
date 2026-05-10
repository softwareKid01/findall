using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using findall.Models.Data;
using findall.Service;
using Microsoft.AspNetCore.Mvc;

namespace findall.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MediaController : ControllerBase
    {
        private readonly S3Service _s3Service;
        private readonly AppDbContext _context;
        private string _mediaUrl;

        public MediaController(S3Service s3Service, AppDbContext context)
        {
            _s3Service = s3Service;
            _context = context;
        }

        public MediaController()
        {
        }
        


        [HttpPost("upload")]
        public async Task<IActionResult> UploadMedia(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            try
            {
                var url = await _s3Service.UploadFileAsync(file);
                SetMediaUrl(url);
                return Ok(new { Url = url });
                

            }
            catch (Exception ex)
            {
                // Log the exception (ex) here as needed
                return StatusCode(500, "An error occurred while uploading the file.");
            }
        }


        public void SetMediaUrl(string url)
        {
            _mediaUrl = url;
            
        }
        public string GetMediaUrl()
        {
            return _mediaUrl;
        }

    }
}