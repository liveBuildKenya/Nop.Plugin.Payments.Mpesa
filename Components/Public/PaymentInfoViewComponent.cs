using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Payments.Mpesa.Models.Public;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.Payments.Mpesa.Components.Public;

/// <summary>
/// Represents the view component to display payment info in the public store
/// </summary>
public class PaymentInfoViewComponent : NopViewComponent
{
    #region Methods

    /// <summary>
    /// Invoke view component
    /// </summary>
    /// <param name="widgetZone">Widget zone name</param>
    /// <param name="additionalData">Additional data</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the view component result
    /// </returns>
    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData)
    {
        var model = new PaymentInfoModel();

        return await ViewAsync("~/Plugins/Payments.Mpesa/Views/Public/PaymentInfo.cshtml", model);
    }

    #endregion
}