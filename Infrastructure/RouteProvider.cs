using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Plugin.Payments.Mpesa.Settings;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc.Routing;
using Nop.Web.Infrastructure;

namespace Nop.Plugin.Payments.Mpesa.Infrastructure
{
    public class RouteProvider : BaseRouteProvider, IRouteProvider
    {
        public int Priority => 0;

        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            endpointRouteBuilder.MapControllerRoute(
                name: MpesaDefaults.Route.Configuration,
                pattern: "Admin/Mpesa/Configure",
                defaults: new { controller = "Mpesa", action = "Configure", area = AreaNames.ADMIN });

            endpointRouteBuilder.MapControllerRoute(name: MpesaDefaults.Route.Webhook,
                pattern: "MpesaWebhook",
                defaults: new { controller = "MpesaWebhook", action = "Index" });

            endpointRouteBuilder.MapControllerRoute(
                name: MpesaDefaults.Route.PasskeyExchange,
                pattern: "mpesa/passkey/exchange",
                defaults: new { controller = "MpesaPasskey", action = "Exchange" });
        }
    }
}
