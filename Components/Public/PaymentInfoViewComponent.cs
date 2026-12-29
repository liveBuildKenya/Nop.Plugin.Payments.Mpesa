using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Nop.Core;
using Nop.Core.Http;
using Nop.Plugin.Payments.Mpesa.Domain;
using Nop.Plugin.Payments.Mpesa.Models.Public;
using Nop.Plugin.Payments.Mpesa.Services;
using Nop.Web.Framework;
using Nop.Web.Framework.Components;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.Payments.Mpesa.Components.Public;

/// <summary>
/// Represents the view component to display payment info in the public store.
/// </summary>
public class PaymentInfoViewComponent : NopViewComponent
{
    private readonly IWorkContext _workContext;
    private readonly IStoreContext _storeContext;
    private readonly IMpesaSettingService _mpesaSettingService;
    private readonly PasskeyLinkHandoffService _handoffService;

    public PaymentInfoViewComponent(
        IWorkContext workContext,
        IStoreContext storeContext,
        IMpesaSettingService mpesaSettingService,
        PasskeyLinkHandoffService handoffService)
    {
        _workContext = workContext;
        _storeContext = storeContext;
        _mpesaSettingService = mpesaSettingService;
        _handoffService = handoffService;
    }

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData)
    {
        var model = new PaymentInfoModel();
        var store = await _storeContext.GetCurrentStoreAsync();
        var (settings, storeId) = await _mpesaSettingService.LoadSettingsAsync(store.Id);

        if (Uri.TryCreate(settings.PulsePasskeyUrl, UriKind.Absolute, out var pulseUri)
            && pulseUri.Scheme == Uri.UriSchemeHttps
            && !string.IsNullOrWhiteSpace(settings.PulsePasskeyStoreKey)
            && !string.IsNullOrWhiteSpace(settings.PulsePasskeyClientId)
            && !string.IsNullOrWhiteSpace(settings.PulsePasskeyClientSecret)
            && !string.IsNullOrWhiteSpace(settings.PulsePasskeySigningSecret))
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var returnUrl = Url.RouteUrl(
                NopRouteNames.Standard.CHECKOUT_PAYMENT_INFO,
                values: null,
                protocol: HttpContext.Request.Scheme);
            var request = new PasskeyLinkRequest
            {
                CustomerId = customer.Id,
                CustomerGuid = customer.CustomerGuid,
                Email = customer.Email,
                Username = customer.Username,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                StoreId = storeId,
                Issuer = new Uri(store.Url).GetLeftPart(UriPartial.Authority),
                Audience = pulseUri.GetLeftPart(UriPartial.Authority),
                StoreUrl = store.Url,
                ReturnUrl = returnUrl
            };

            var code = await _handoffService.CreateCodeAsync(request);
            model.PulsePasskeyLink = QueryHelpers.AddQueryString(
                settings.PulsePasskeyUrl,
                new Dictionary<string, string>
                {
                    ["storeKey"] = settings.PulsePasskeyStoreKey,
                    ["code"] = code
                });
        }

        return await ViewAsync("~/Plugins/Payments.Mpesa/Views/Public/PaymentInfo.cshtml", model);
    }
}

