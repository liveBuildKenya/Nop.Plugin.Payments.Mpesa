namespace Nop.Plugin.Payments.Mpesa.Models.Public
{
    /// <summary>
    /// Represents the payment information model
    /// </summary>
    public class PaymentInfoModel
    {
        /// <summary>
        /// Gets or sets the customer payment number
        /// </summary>
        public string CustomerPaymentNumber { get; set; }

        public string PulsePasskeyLink { get; set; }
    }
}
