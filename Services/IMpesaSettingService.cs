using Nop.Plugin.Payments.Mpesa.Settings;
using System.Linq.Expressions;

namespace Nop.Plugin.Payments.Mpesa.Services
{
    public interface IMpesaSettingService
    {
        /// <summary>
        /// Loads the mpesa settings for a given store. If no storeId is provided, it loads the settings for the current store.
        /// </summary>
        /// <param name="storeId">Store Id</param>
        /// <returns></returns>
        Task<(MpesaSettings Settings, int StoreId)> LoadSettingsAsync(int? storeId = null);

        /// <summary>
        /// Saves a specific setting for a given store. If no storeId is provided, it saves the setting for the current store.
        /// </summary>
        /// <typeparam name="TPropType"></typeparam>
        /// <param name="settings"></param>
        /// <param name="keySelector"></param>
        /// <param name="storeId"></param>
        /// <param name="overrideForStore"></param>
        /// <returns></returns>
        Task SaveSettingAsync<TPropType>(MpesaSettings settings, Expression<Func<MpesaSettings, TPropType>> keySelector,
            int storeId, bool? overrideForStore = null);
    }
}
