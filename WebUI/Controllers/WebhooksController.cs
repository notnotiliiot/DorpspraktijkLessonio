using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Infrastructure.Payments;

namespace WebUI.Controllers
{
    [ApiController]
    [Route("api/webhooks")]
    public class WebhooksController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public WebhooksController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost("mollie")]
        public async Task<IActionResult> MollieWebhook([FromForm] string id)
        {
            await _paymentService.HandleWebhookAsync(id);
            return Ok();
        }
    }
}
