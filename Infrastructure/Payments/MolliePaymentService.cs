using Mollie.Api.Client;
using Mollie.Api.Models.Payment.Response;
using Mollie.Api.Models.Payment.Request;
using Mollie.Api.Models;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;

namespace Infrastructure.Payments
{
    public interface IPaymentService
    {
        Task<string> CreatePaymentAsync(Guid clientId, decimal amount, int credits);
        Task HandleWebhookAsync(string paymentId);
        Task<string> GetPaymentStatusAsync(string paymentId);
    }

    public class MolliePaymentService : IPaymentService
    {
        private readonly PaymentClient _paymentClient;
        private readonly IConfiguration _configuration;
        // private readonly ICreditTransactionService _creditService; // Uncomment and inject as needed

        public MolliePaymentService(IConfiguration configuration)
        {
            _configuration = configuration;
            _paymentClient = new PaymentClient(_configuration["Mollie:ApiKey"]);
        }

        public async Task<string> CreatePaymentAsync(Guid clientId, decimal amount, int credits)
        {
            var metadataObj = new { clientId = clientId.ToString(), credits = credits.ToString() };
            var paymentRequest = new PaymentRequest()
            {
                Amount = new Amount("EUR", amount),
                Description = $"Purchase of {credits} credits",
                RedirectUrl = _configuration["Mollie:RedirectUrl"],
                WebhookUrl = _configuration["Mollie:WebhookUrl"],
                Metadata = JsonSerializer.Serialize(metadataObj)
            };

            PaymentResponse payment = await _paymentClient.CreatePaymentAsync(paymentRequest);
            return payment.Links.Checkout.Href;
        }

        public async Task HandleWebhookAsync(string paymentId)
        {
            PaymentResponse payment = await _paymentClient.GetPaymentAsync(paymentId);
            if (payment.Status == "paid")
            {
                var metadataJson = payment.Metadata as string;
                if (!string.IsNullOrEmpty(metadataJson))
                {
                    var metadata = JsonSerializer.Deserialize<MetadataModel>(metadataJson);
                    var clientId = Guid.Parse(metadata.clientId);
                    var credits = int.Parse(metadata.credits);
                    // await _creditService.AddCreditsAsync(clientId, credits, paymentId); // Uncomment when service is available
                }
            }
        }

        public async Task<string> GetPaymentStatusAsync(string paymentId)
        {
            PaymentResponse payment = await _paymentClient.GetPaymentAsync(paymentId);
            return payment.Status;
        }
        public class MetadataModel
        {
            public string clientId { get; set; }
            public string credits { get; set; }
        }
    }
}
