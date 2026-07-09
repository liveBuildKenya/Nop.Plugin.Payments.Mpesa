using Nop.Core.Configuration;

namespace Nop.Plugin.Payments.Mpesa.Settings
{
    /// <summary>
    /// Represents payment mpesa settings
    /// </summary>
    public class MpesaSettings : ISettings
    {
        /// <summary>
        /// Gets or sets a value indicating whether to use sandbox environment
        /// </summary>
        public bool UseSandbox { get; set; }

        /// <summary>
        /// Gets or sets the service base url
        /// </summary>
        public string ServiceBaseUrl { get; set; }

        /// <summary>
        /// Gets or sets a value indicating the webhook url for receiving payment notifications
        /// </summary>
        public string WebhookUrl { get; set; }

        /// <summary>
        /// Gets or sets the additional fee
        /// </summary>
        public decimal AdditionalFee { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to use percentage for additional fee
        /// </summary>
        public bool AdditionalFeeUsePercentage { get; set; }

        /// <summary>
        /// Gets or sets the short code
        /// </summary>
        public string ShortCode { get; set; }

        /// <summary>
        /// Gets or sets the key secret
        /// </summary>
        public string KeySecret { get; set; }

        /// <summary>
        /// Gets or sets the passkey
        /// </summary>
        public string Passkey { get; set; }
    }
}

