using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Nop.Core.Domain.Payments;
using Nop.Plugin.Payments.Mpesa.Models.Public;
using Nop.Plugin.Payments.Mpesa.Settings;
using Nop.Services.Orders;

namespace Nop.Plugin.Payments.Mpesa.Controllers
{
    public class MpesaWebhookController : Controller
    {
        private readonly ILogger<MpesaWebhookController> _logger;
        private readonly IOrderService _orderService;
        private readonly IOrderProcessingService _orderProcessingService;

        public MpesaWebhookController(ILogger<MpesaWebhookController> logger,
            IOrderService orderService,
            IOrderProcessingService orderProcessingService)
        {
            _logger = logger;
            _orderService = orderService;
            _orderProcessingService = orderProcessingService;
        }
        public async Task<IActionResult> Index()
        {
            //get request content
            var webhookEvent = string.Empty;
            using (var streamReader = new StreamReader(Request.Body))
                webhookEvent = await streamReader.ReadToEndAsync();

            var stkCallbackModel = JsonConvert.DeserializeObject<StkCallbackModel>(webhookEvent);

            var pendingOrders = await _orderService.SearchOrdersAsync(
                psIds: [(int)PaymentStatus.Pending],
                paymentMethodSystemName: MpesaDefaults.SystemName);

            var pendingOrder = pendingOrders
                .Where(order => order.CaptureTransactionId == stkCallbackModel.Body.stkCallback.CheckoutRequestID)
                .FirstOrDefault();

            if (pendingOrder != null && stkCallbackModel.Body.stkCallback.ResultCode == "0")
            {
                pendingOrder.CaptureTransactionResult = stkCallbackModel.Body.stkCallback.ResultDesc;

                await _orderProcessingService.MarkOrderAsPaidAsync(pendingOrder);
            }


            _logger.LogError(webhookEvent);

            return Ok();
        }
    }
}
