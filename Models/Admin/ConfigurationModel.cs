using Nop.Web.Framework.Models;

namespace Nop.Plugin.Payments.Mpesa.Models.Admin
{
    public record ConfigurationModel : BaseNopModel
    {
        /// <summary>
        /// Gets or sets the short code
        /// </summary>
        public string ShortCode { get; set; }

        /// <summary>
        /// Gets or sets the consumer key
        /// </summary>
        public string ConsumerKey { get; set; }

        /// <summary>
        /// Gets or sets the consumer secret
        /// </summary>
        public string ConsumerSecret { get; set; }

        /// <summary>
        /// Gets or sets the webhook url for receiving payment notifications
        /// </summary>
        public string WebhookUrl { get; set; }

        /// <summary>
        /// Gets or sets the passkey
        /// </summary>
        public string Passkey { get; set; }

        /// <summary>
        /// Gets or sets the additional fee
        /// </summary>
        public decimal AdditionalFee { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to use percentage for additional fee
        /// </summary>
        public bool AdditionalFeeUsePercentage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to use sandbox environment
        /// </summary>
        public bool UseSandbox { get; set; }
    }
}
