using Microsoft.AspNetCore.Mvc;
using Mpesa.Gate.Common;
using Mpesa.Gate.Models.OAuth;
using Newtonsoft.Json;
using Nop.Plugin.Payments.Mpesa.Models.Admin;
using Nop.Plugin.Payments.Mpesa.Services;
using Nop.Services.Configuration;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;
using System.Text;

namespace Nop.Plugin.Payments.Mpesa.Controllers
{
    /// <summary>
    /// Represents the Mpesa controller
    /// </summary>
    [Area(AreaNames.ADMIN)]
    [AutoValidateAntiforgeryToken]
    [ValidateIpAddress]
    [AuthorizeAdmin]
    public class MpesaController : BasePaymentController
    {
        #region Fields

        private readonly IMpesaSettingService _mpesaSettingService;
        private readonly ISettingService _settingService;
        private readonly IEncryptionService _encryptionService;

        #endregion

        #region Constructor

        public MpesaController(IMpesaSettingService mpesaSettingService,
            ISettingService settingService,
            IEncryptionService encryptionService)
        {
            _mpesaSettingService = mpesaSettingService;
            _settingService = settingService;
            _encryptionService = encryptionService;
        }

        #endregion

        #region Methods

        [CheckPermission(StandardPermission.Configuration.MANAGE_PAYMENT_METHODS)]
        public async Task<IActionResult> Configure()
        {
            var loadedSettings = await _mpesaSettingService.LoadSettingsAsync();
            var keySecret = _encryptionService.DecryptText(loadedSettings.Settings.KeySecret);
            var oAuthModel = new OAuthModel();

            if (keySecret != null)
                oAuthModel = JsonConvert.DeserializeObject<OAuthModel>(keySecret);

            var passkey = _encryptionService.DecryptText(loadedSettings.Settings.Passkey);

            var model = new ConfigurationModel
            {
                UseSandbox = loadedSettings.Settings.UseSandbox,
                AdditionalFee = loadedSettings.Settings.AdditionalFee,
                AdditionalFeeUsePercentage = loadedSettings.Settings.AdditionalFeeUsePercentage,
                ShortCode = loadedSettings.Settings.ShortCode,
                ConsumerKey = oAuthModel.ConsumerKey,
                ConsumerSecret = oAuthModel.ConsumerSecret,
                WebhookUrl = loadedSettings.Settings.WebhookUrl,
                Passkey = passkey,
                PulsePasskeyUrl = loadedSettings.Settings.PulsePasskeyUrl,
                PulsePasskeyStoreKey = loadedSettings.Settings.PulsePasskeyStoreKey,
                PulsePasskeyClientId = loadedSettings.Settings.PulsePasskeyClientId,
                PulsePasskeyClientSecret = _encryptionService.DecryptText(loadedSettings.Settings.PulsePasskeyClientSecret),
                PulsePasskeySigningSecret = _encryptionService.DecryptText(loadedSettings.Settings.PulsePasskeySigningSecret)
            };

            return View("~/Plugins/Payments.Mpesa/Views/Admin/Configure.cshtml", model);
        }

        [HttpPost]
        [CheckPermission(StandardPermission.Configuration.MANAGE_PAYMENT_METHODS)]
        public async Task<IActionResult> Configure(ConfigurationModel configurationModel)
        {
            if (!ModelState.IsValid)
                return await Configure();

            var passkeyLinkConfigured = !string.IsNullOrWhiteSpace(configurationModel.PulsePasskeyUrl)
                || !string.IsNullOrWhiteSpace(configurationModel.PulsePasskeyStoreKey)
                || !string.IsNullOrWhiteSpace(configurationModel.PulsePasskeyClientId)
                || !string.IsNullOrWhiteSpace(configurationModel.PulsePasskeyClientSecret)
                || !string.IsNullOrWhiteSpace(configurationModel.PulsePasskeySigningSecret);
            if (passkeyLinkConfigured)
            {
                if (!Uri.TryCreate(configurationModel.PulsePasskeyUrl, UriKind.Absolute, out var pulseUri)
                    || pulseUri.Scheme != Uri.UriSchemeHttps)
                    ModelState.AddModelError(nameof(configurationModel.PulsePasskeyUrl), "Enter the HTTPS Pulse /account-link URL.");
                if (string.IsNullOrWhiteSpace(configurationModel.PulsePasskeyStoreKey))
                    ModelState.AddModelError(nameof(configurationModel.PulsePasskeyStoreKey), "Pulse store key is required.");
                if (string.IsNullOrWhiteSpace(configurationModel.PulsePasskeyClientId))
                    ModelState.AddModelError(nameof(configurationModel.PulsePasskeyClientId), "Pulse client ID is required.");
                if (Encoding.UTF8.GetByteCount(configurationModel.PulsePasskeyClientSecret ?? string.Empty) < 32)
                    ModelState.AddModelError(nameof(configurationModel.PulsePasskeyClientSecret), "Pulse client secret must be at least 32 bytes.");
                if (Encoding.UTF8.GetByteCount(configurationModel.PulsePasskeySigningSecret ?? string.Empty) < 32)
                    ModelState.AddModelError(nameof(configurationModel.PulsePasskeySigningSecret), "Pulse signing secret must be at least 32 bytes.");

                if (!ModelState.IsValid)
                    return await Configure();
            }
            var loadedSettings = await _mpesaSettingService.LoadSettingsAsync();

            var oAuthModel = new OAuthModel
            {
                ConsumerKey = configurationModel.ConsumerKey,
                ConsumerSecret = configurationModel.ConsumerSecret
            };

            var keySecret = _encryptionService.EncryptText(JsonConvert.SerializeObject(oAuthModel));
            var passkey = _encryptionService.EncryptText(configurationModel.Passkey);
            var pulsePasskeySigningSecret = _encryptionService.EncryptText(configurationModel.PulsePasskeySigningSecret);
            var pulsePasskeyClientSecret = _encryptionService.EncryptText(configurationModel.PulsePasskeyClientSecret);

            loadedSettings.Settings.UseSandbox = configurationModel.UseSandbox;
            loadedSettings.Settings.AdditionalFee = configurationModel.AdditionalFee;
            loadedSettings.Settings.AdditionalFeeUsePercentage = configurationModel.AdditionalFeeUsePercentage;
            loadedSettings.Settings.ShortCode = configurationModel.ShortCode;
            loadedSettings.Settings.KeySecret = keySecret;
            loadedSettings.Settings.Passkey = passkey;
            loadedSettings.Settings.WebhookUrl = configurationModel.WebhookUrl;
            loadedSettings.Settings.PulsePasskeyUrl = configurationModel.PulsePasskeyUrl?.Trim();
            loadedSettings.Settings.PulsePasskeyStoreKey = configurationModel.PulsePasskeyStoreKey?.Trim();
            loadedSettings.Settings.PulsePasskeyClientId = configurationModel.PulsePasskeyClientId?.Trim();
            loadedSettings.Settings.PulsePasskeyClientSecret = pulsePasskeyClientSecret;
            loadedSettings.Settings.PulsePasskeySigningSecret = pulsePasskeySigningSecret;

            if (configurationModel.UseSandbox)
                loadedSettings.Settings.ServiceBaseUrl = SystemEnvironmentUrl.Sandbox;
            else
                loadedSettings.Settings.ServiceBaseUrl = SystemEnvironmentUrl.Production;

            await _mpesaSettingService.SaveSettingAsync(loadedSettings.Settings, setting => setting.ServiceBaseUrl, loadedSettings.StoreId);
            await _mpesaSettingService.SaveSettingAsync(loadedSettings.Settings, setting => setting.UseSandbox, loadedSettings.StoreId);
            await _mpesaSettingService.SaveSettingAsync(loadedSettings.Settings, setting => setting.AdditionalFee, loadedSettings.StoreId);
            await _mpesaSettingService.SaveSettingAsync(loadedSettings.Settings, setting => setting.AdditionalFeeUsePercentage, loadedSettings.StoreId);
            await _mpesaSettingService.SaveSettingAsync(loadedSettings.Settings, setting => setting.ShortCode, loadedSettings.StoreId);
            await _mpesaSettingService.SaveSettingAsync(loadedSettings.Settings, setting => setting.KeySecret, loadedSettings.StoreId);
            await _mpesaSettingService.SaveSettingAsync(loadedSettings.Settings, setting => setting.Passkey, loadedSettings.StoreId);
            await _mpesaSettingService.SaveSettingAsync(loadedSettings.Settings, setting => setting.WebhookUrl, loadedSettings.StoreId);
            await _mpesaSettingService.SaveSettingAsync(loadedSettings.Settings, setting => setting.PulsePasskeyUrl, loadedSettings.StoreId);
            await _mpesaSettingService.SaveSettingAsync(loadedSettings.Settings, setting => setting.PulsePasskeyStoreKey, loadedSettings.StoreId);
            await _mpesaSettingService.SaveSettingAsync(loadedSettings.Settings, setting => setting.PulsePasskeyClientId, loadedSettings.StoreId);
            await _mpesaSettingService.SaveSettingAsync(loadedSettings.Settings, setting => setting.PulsePasskeyClientSecret, loadedSettings.StoreId);
            await _mpesaSettingService.SaveSettingAsync(loadedSettings.Settings, setting => setting.PulsePasskeySigningSecret, loadedSettings.StoreId);
            await _settingService.ClearCacheAsync();

            return RedirectToAction("Configure");
        }

        #endregion
    }
}


