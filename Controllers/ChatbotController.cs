using Microsoft.AspNetCore.Mvc;
using project.DTO.ChatRequestDto;
using project.Services;


namespace project.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatbotController : Controller
    {

        private readonly ChatbotService _chatbotService;

        public ChatbotController(ChatbotService chatbotService)
        {
            _chatbotService = chatbotService;
        }

        [HttpPost("ask")]
        public async Task<IActionResult> Ask([FromBody] ChatRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Message))
                return BadRequest("Message is required.");

            var response = await _chatbotService.GetChatbotResponse(dto.Message);
            return Ok(new { response });
        }


    }
}
