using Mpesa.Gate.Common;
using Mpesa.Gate.Models.LipaNaMpesa;
using Mpesa.Gate.Models.OAuth;
using Mpesa.Gate.Services;
using Newtonsoft.Json;
using Nop.Core.Domain.Payments;
using Nop.Plugin.Payments.Mpesa.Services;
using Nop.Plugin.Payments.Mpesa.Settings;
using Nop.Services.Orders;
using Nop.Services.ScheduleTasks;
using Nop.Services.Security;

namespace Nop.Plugin.Payments.Mpesa.Reminders
{
    public class ProcessMpesaOrders : IScheduleTask
    {
        private readonly IOrderService _orderService;
        private readonly IOrderProcessingService _orderProcessingService;
        private readonly IMpesaSettingService _mpesaSettingService;
        private readonly IEncryptionService _encryptionService;
        private readonly MpesaApiService _mpesaApiService;
        private static readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);

        public ProcessMpesaOrders(IOrderService orderService,
            IOrderProcessingService orderProcessingService,
            IMpesaSettingService mpesaSettingService,
            IEncryptionService encryptionService,
            MpesaApiService mpesaApiService)
        {
            _orderService = orderService;
            _orderProcessingService = orderProcessingService;
            _mpesaSettingService = mpesaSettingService;
            _encryptionService = encryptionService;
            _mpesaApiService = mpesaApiService;
        }
        public async Task ExecuteAsync()
        {
            await _lock.WaitAsync();
            try
            {
                var loadedSettings = await _mpesaSettingService.LoadSettingsAsync();
                var keySecret = _encryptionService.DecryptText(loadedSettings.Settings.KeySecret);
                var oAuthModel = JsonConvert.DeserializeObject<OAuthModel>(keySecret);
                var passkey = _encryptionService.DecryptText(loadedSettings.Settings.Passkey);
                var mpesaHelper = MpesaHelper.GenerateMpesaPassword(loadedSettings.Settings.ShortCode, passkey);


                var pendingOrders = await _orderService.SearchOrdersAsync(
                    psIds: [(int)PaymentStatus.Pending],
                    paymentMethodSystemName: MpesaDefaults.SystemName);

                foreach (var order in pendingOrders)
                {

                    var lipaNaMpesaQueryRequestModel = new LipaNaMpesaQueryRequestModel
                    {
                        BusinessShortCode = loadedSettings.Settings.ShortCode,
                        Password = mpesaHelper.Password,
                        CheckoutRequestID = order.CaptureTransactionId,
                        Timestamp = mpesaHelper.TimeStamp
                    };

                    _mpesaApiService.SetBaseUrl(SystemEnvironmentUrl.Sandbox);

                    var oAuthResponse = await _mpesaApiService.GenerateAccessToken("oauth/v1/generate?grant_type=client_credentials", oAuthModel.EncodedKeySecret);

                    var lipaNaMpesaQueryResponseModel = await _mpesaApiService.LipaNaMpesaQuery("mpesa/stkpushquery/v1/query", lipaNaMpesaQueryRequestModel, oAuthResponse);

                    if (lipaNaMpesaQueryResponseModel.ResultCode == "0")
                    {
                        order.CaptureTransactionResult = lipaNaMpesaQueryResponseModel.ResultDesc;

                        await _orderProcessingService.MarkOrderAsPaidAsync(order);
                    }

                    await Task.Delay(2000);
                }
            }
            finally
            {
                _lock.Release();
            }
        }
    }
}
