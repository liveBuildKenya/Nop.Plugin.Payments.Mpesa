
using Microsoft.AspNetCore.Http;
using Mpesa.Gate.Common;
using Mpesa.Gate.Models.LipaNaMpesa;
using Mpesa.Gate.Models.OAuth;
using Mpesa.Gate.Services;
using Newtonsoft.Json;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Plugin.Payments.Mpesa.Components.Public;
using Nop.Plugin.Payments.Mpesa.Services;
using Nop.Plugin.Payments.Mpesa.Settings;
using Nop.Services.Cms;
using Nop.Services.Orders;
using Nop.Services.Payments;
using Nop.Services.Plugins;
using Nop.Services.Security;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.Payments.Mpesa
{
    /// <summary>
    /// Represents the Mpesa plugin
    /// </summary>
    public class MpesaPlugin : BasePlugin, IPaymentMethod, IWidgetPlugin
    {
        #region Fields

        private readonly MpesaApiService _mpesaApiService;
        private readonly IMpesaSettingService _mpesaSettingService;
        private readonly IEncryptionService _encryptionService;
        private readonly INopUrlHelper _nopUrlHelper;

        #endregion

        #region Constructor

        public MpesaPlugin(MpesaApiService mpesaApiService,
            IMpesaSettingService mpesaSettingService,
            IEncryptionService encryptionService,
            INopUrlHelper nopUrlHelper)
        {
            _mpesaApiService = mpesaApiService;
            _mpesaSettingService = mpesaSettingService;
            _encryptionService = encryptionService;
            _nopUrlHelper = nopUrlHelper;
        }

        #endregion

        #region Payment Properties

        public bool SupportCapture => false;

        public bool SupportPartiallyRefund => false;

        public bool SupportRefund => false;

        public bool SupportVoid => false;

        public RecurringPaymentType RecurringPaymentType => RecurringPaymentType.NotSupported;

        public PaymentMethodType PaymentMethodType => PaymentMethodType.Standard;

        public bool SkipPaymentInfo => false;

        public bool HideInWidgetList => false;

        #endregion

        #region Payment Methods

        public Task<CancelRecurringPaymentResult> CancelRecurringPaymentAsync(CancelRecurringPaymentRequest cancelPaymentRequest)
        {
            throw new NotImplementedException();
        }

        public Task<bool> CanRePostProcessPaymentAsync(Order order)
        {
            throw new NotImplementedException();
        }

        public async Task<CapturePaymentResult> CaptureAsync(CapturePaymentRequest capturePaymentRequest)
        {

            return new CapturePaymentResult
            {
                Errors = new List<string>
                {
                    "Cupture not supported"
                }
            };
        }

        public Task<decimal> GetAdditionalHandlingFeeAsync(IList<ShoppingCartItem> cart)
        {
            return Task.FromResult(0m);
        }

        public Task<ProcessPaymentRequest> GetPaymentInfoAsync(IFormCollection form)
        {
            var request = new ProcessPaymentRequest();

            // Capture the phone number from the form
            if (form.TryGetValue("CustomerPaymentNumber", out var customerPaymentNumber))
            {
                var paymentNumber = new CustomValue("CustomerPaymentNumber", customerPaymentNumber);

                request.CustomValues.Add(paymentNumber);
            }

            return Task.FromResult(request);
        }

        public Task<string> GetPaymentMethodDescriptionAsync()
        {
            return Task.FromResult("Pay with Safaricom Lipa Na M-Pesa");
        }

        public Type GetPublicViewComponent()
        {
            return typeof(PaymentInfoViewComponent);
        }


        public Task<bool> HidePaymentMethodAsync(IList<ShoppingCartItem> cart)
        {
            //Logic for when not to use this payment method.
            return Task.FromResult(false);
        }

        public Task PostProcessPaymentAsync(PostProcessPaymentRequest postProcessPaymentRequest)
        {
            return Task.CompletedTask;
        }

        public async Task<ProcessPaymentResult> ProcessPaymentAsync(ProcessPaymentRequest processPaymentRequest)
        {
            var loadedSettings = await _mpesaSettingService.LoadSettingsAsync();
            var keySecret = _encryptionService.DecryptText(loadedSettings.Settings.KeySecret);
            var oAuthModel = JsonConvert.DeserializeObject<OAuthModel>(keySecret);
            var passkey = _encryptionService.DecryptText(loadedSettings.Settings.Passkey);
            var mpesaHelper = MpesaHelper.GenerateMpesaPassword(loadedSettings.Settings.ShortCode, passkey);
            var customerPhoneNumber = processPaymentRequest.CustomValues
                .Where(customValue => customValue.Name == "CustomerPaymentNumber")
                .First().Value;

            var lnmModel = new LipaNaMpesaRequestModel
            {
                BusinessShortCode = loadedSettings.Settings.ShortCode,
                Password = mpesaHelper.Password,
                Timestamp = mpesaHelper.TimeStamp,
                TransactionType = "CustomerPayBillOnline",
                Amount = "1",
                PartyA = customerPhoneNumber,
                PartyB = loadedSettings.Settings.ShortCode,
                PhoneNumber = customerPhoneNumber,
                CallBackUrl = loadedSettings.Settings.WebhookUrl,
                AccountReference = "nopDevTest",
                TransactionDescription = "Lipia kitu",
            };

            _mpesaApiService.SetBaseUrl(SystemEnvironmentUrl.Sandbox);

            var oAuthResponse = await _mpesaApiService.GenerateAccessToken("oauth/v1/generate?grant_type=client_credentials", oAuthModel.EncodedKeySecret);

            var lnmResponse = await _mpesaApiService.LipaNaMpesa("mpesa/stkpush/v1/processrequest", lnmModel, oAuthResponse);
            return new ProcessPaymentResult
            {
                CaptureTransactionId = lnmResponse.CheckoutRequestID,
                NewPaymentStatus = PaymentStatus.Pending
            };
        }

        public Task<ProcessPaymentResult> ProcessRecurringPaymentAsync(ProcessPaymentRequest processPaymentRequest)
        {
            throw new NotImplementedException();
        }

        public Task<RefundPaymentResult> RefundAsync(RefundPaymentRequest refundPaymentRequest)
        {
            throw new NotImplementedException();
        }

        public Task<IList<string>> ValidatePaymentFormAsync(IFormCollection form)
        {
            return Task.FromResult<IList<string>>(new List<string>());
        }

        public Task<VoidPaymentResult> VoidAsync(VoidPaymentRequest voidPaymentRequest)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Widget Methods

        public Type GetWidgetViewComponent(string widgetZone)
        {
            throw new NotImplementedException();
        }

        public Task<IList<string>> GetWidgetZonesAsync()
        {
            throw new NotImplementedException();
        }

        #endregion

        public override string GetConfigurationPageUrl()
        {
            return _nopUrlHelper.RouteUrl(MpesaDefaults.Route.Configuration);
        }
    }
}
