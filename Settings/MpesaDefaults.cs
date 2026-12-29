namespace Nop.Plugin.Payments.Mpesa.Settings
{
    public static class MpesaDefaults
    {
        public static string SystemName => "Payments.Mpesa";
        public static (string Sandbox, string Production) ServiceBaseUrl => ("https://sandbox.safaricom.co.ke", "https://api.safaricom.co.ke");
        public static class Route
        {
            public static string Configuration = "Plugin.Payments.Mpesa.Configure";

            public static string Webhook = "Plugin.Payments.Mpesa.Webhook";

            public static string PasskeyExchange = "Plugin.Payments.Mpesa.PasskeyExchange";
        }
    }
}
