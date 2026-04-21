using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RagApi.Services;

namespace RagApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly ChatService _chat;

        public ChatController(ChatService chat)
        {
            _chat = chat;
        }

        [HttpPost]
        public async Task<IActionResult> Ask([FromBody] string question)
        {
            try
            {
                var result = await _chat.Ask(question);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
