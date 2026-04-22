using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RagApi.Services;
using RagApi.Services.Interface;

namespace RagApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadController : ControllerBase
    {

        private readonly UploadService _upload;
        private readonly IQdrantService _qdrantService;

        public UploadController(UploadService upload,IQdrantService qdrantService)
        {
            _upload = upload;
            _qdrantService = qdrantService;
        }


        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded");

            try
            {
                var chunkCount = await _upload.ProcessUploadAsync(file);

                return Ok(new
                {
                    message = "Uploaded successfully",
                    chunkCount = chunkCount
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("test-qdrant")]
        public async Task<IActionResult> TestQdrant()
        {
            try
            {   

                var info = await _qdrantService.GetCollectionInfoAsync();

                return Ok(new { message = "Qdrant test successful", info });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }

        }
    }
}
