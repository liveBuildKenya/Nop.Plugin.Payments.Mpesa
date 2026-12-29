using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.Payments.Mpesa.Models.Public;
using Nop.Plugin.Payments.Mpesa.Services;
using Nop.Services.Security;
using System.Security.Cryptography;
using System.Text;

namespace Nop.Plugin.Payments.Mpesa.Controllers;

/// <summary>
/// Server-to-server account-link code exchange called by Pulse.
/// </summary>
[AllowAnonymous]
[IgnoreAntiforgeryToken]
public class MpesaPasskeyController : Controller
{
    private readonly IStoreContext _storeContext;
    private readonly IMpesaSettingService _mpesaSettingService;
    private readonly IEncryptionService _encryptionService;
    private readonly PasskeyLinkHandoffService _handoffService;

    public MpesaPasskeyController(
        IStoreContext storeContext,
        IMpesaSettingService mpesaSettingService,
        IEncryptionService encryptionService,
        PasskeyLinkHandoffService handoffService)
    {
        _storeContext = storeContext;
        _mpesaSettingService = mpesaSettingService;
        _encryptionService = encryptionService;
        _handoffService = handoffService;
    }

    [HttpPost]
    public async Task<IActionResult> Exchange([FromBody] PasskeyExchangeRequest request)
    {
        Response.Headers.CacheControl = "no-store";
        Response.Headers.Pragma = "no-cache";

        if (request is null || string.IsNullOrWhiteSpace(request.Code))
            return BadRequest();

        var store = await _storeContext.GetCurrentStoreAsync();
        var (settings, _) = await _mpesaSettingService.LoadSettingsAsync(store.Id);
        var expectedClientId = settings.PulsePasskeyClientId ?? string.Empty;
        var expectedClientSecret = _encryptionService.DecryptText(settings.PulsePasskeyClientSecret) ?? string.Empty;
        var signingSecret = _encryptionService.DecryptText(settings.PulsePasskeySigningSecret) ?? string.Empty;
        var authorization = Request.Headers.Authorization.ToString();
        var clientSecret = authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
            ? authorization["Bearer ".Length..]
            : string.Empty;
        var clientId = Request.Headers["X-Client-Id"].ToString();

        if (!Matches(clientId, expectedClientId)
            || !Matches(clientSecret, expectedClientSecret)
            || Encoding.UTF8.GetByteCount(expectedClientSecret) < 32
            || Encoding.UTF8.GetByteCount(signingSecret) < 32)
            return Unauthorized();

        var signedHandoff = await _handoffService.RedeemCodeAsync(request.Code, store.Id, signingSecret);
        if (signedHandoff is null)
            return BadRequest(new { message = "The account-link code is invalid, expired, or already used." });

        return Ok(new PasskeyExchangeResponse(signedHandoff.Handoff, signedHandoff.Signature));
    }

    private static bool Matches(string actual, string expected)
    {
        var actualBytes = Encoding.UTF8.GetBytes(actual);
        var expectedBytes = Encoding.UTF8.GetBytes(expected);
        return actualBytes.Length == expectedBytes.Length
            && CryptographicOperations.FixedTimeEquals(actualBytes, expectedBytes);
    }
}
