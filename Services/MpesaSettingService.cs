using Nop.Core;
using Nop.Plugin.Payments.Mpesa.Settings;
using Nop.Services.Configuration;
using System.Linq.Expressions;

namespace Nop.Plugin.Payments.Mpesa.Services
{
    public class MpesaSettingService : IMpesaSettingService
    {
        private readonly IStoreContext _storeContext;
        private readonly ISettingService _settingService;

        public MpesaSettingService(IStoreContext storeContext,
            ISettingService settingService)
        {
            _storeContext = storeContext;
            _settingService = settingService;
        }
        public async Task<(MpesaSettings Settings, int StoreId)> LoadSettingsAsync(int? storeId = null)
        {
            if (storeId == null)
                storeId = await _storeContext.GetActiveStoreScopeConfigurationAsync();

            var settings = await _settingService.LoadSettingAsync<MpesaSettings>(storeId ?? 0);

            return (settings, storeId ?? 0);
        }

        public async Task SaveSettingAsync<TPropType>(MpesaSettings settings, Expression<Func<MpesaSettings, TPropType>> keySelector,
            int storeId, bool? overrideForStore = null)
        {
            //save overridden settings
            await _settingService.SaveSettingOverridablePerStoreAsync(settings, keySelector, overrideForStore ?? true, storeId, false);

            //save shared settings
            if (storeId > 0 && overrideForStore is null)
                await _settingService.SaveSettingOverridablePerStoreAsync(settings, keySelector, true, 0, false);
        }
    }
}
