namespace Nop.Plugin.Payments.Mpesa.Models.Public;

public sealed record PasskeyExchangeResponse(string Handoff, string Signature);
