namespace Nop.Plugin.Payments.Mpesa.Models.Public
{
    public class StkCallbackModel
    {
        public Body Body { get; set; }
    }

    public class Body
    {
        public StkCallback stkCallback { get; set; }
    }

    public class StkCallback
    {
        public string MerchantRequestID { get; set; }
        public string CheckoutRequestID { get; set; }
        public string ResultCode { get; set; }
        public string ResultDesc { get; set; }
    }
}
