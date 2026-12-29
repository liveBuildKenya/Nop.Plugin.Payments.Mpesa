using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Mpesa.Gate;
using Nop.Core.Infrastructure;
using Nop.Plugin.Payments.Mpesa.Services;

namespace Nop.Plugin.Payments.Mpesa.Infrastructure
{
    /// <summary>
    /// Represents the startup class for the Mpesa plugin to configure services and dependencies.
    /// </summary>
    public class MpesaStartup : INopStartup
    {
        #region Properties

        public int Order => 99999;

        #endregion

        #region Methods

        public void Configure(IApplicationBuilder application)
        {
        }

        public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddMpesaServices();
            services.AddTransient<IMpesaSettingService, MpesaSettingService>();
            services.AddScoped<PasskeyLinkHandoffService>();
        }

        #endregion
    }
}
