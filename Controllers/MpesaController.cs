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
                Passkey = passkey
            };

            return View("~/Plugins/Payments.Mpesa/Views/Admin/Configure.cshtml", model);
        }

        [HttpPost]
        [CheckPermission(StandardPermission.Configuration.MANAGE_PAYMENT_METHODS)]
        public async Task<IActionResult> Configure(ConfigurationModel configurationModel)
        {
            if (!ModelState.IsValid)
                return await Configure();

            var loadedSettings = await _mpesaSettingService.LoadSettingsAsync();

            var oAuthModel = new OAuthModel
            {
                ConsumerKey = configurationModel.ConsumerKey,
                ConsumerSecret = configurationModel.ConsumerSecret
            };

            var keySecret = _encryptionService.EncryptText(JsonConvert.SerializeObject(oAuthModel));
            var passkey = _encryptionService.EncryptText(configurationModel.Passkey);

            loadedSettings.Settings.UseSandbox = configurationModel.UseSandbox;
            loadedSettings.Settings.AdditionalFee = configurationModel.AdditionalFee;
            loadedSettings.Settings.AdditionalFeeUsePercentage = configurationModel.AdditionalFeeUsePercentage;
            loadedSettings.Settings.ShortCode = configurationModel.ShortCode;
            loadedSettings.Settings.KeySecret = keySecret;
            loadedSettings.Settings.Passkey = passkey;
            loadedSettings.Settings.WebhookUrl = configurationModel.WebhookUrl;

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
            await _settingService.ClearCacheAsync();

            return RedirectToAction("Configure");
        }

        #endregion
    }
}
