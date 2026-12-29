using Microsoft.AspNetCore.WebUtilities;
using Nop.Data;
using Nop.Plugin.Payments.Mpesa.Domain;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Nop.Plugin.Payments.Mpesa.Services;

/// <summary>
/// Creates and atomically redeems one time Pulse account-link codes.
/// </summary>
public class PasskeyLinkHandoffService
{
    private readonly IRepository<PasskeyLinkRequest> _requestRepository;

    public PasskeyLinkHandoffService(IRepository<PasskeyLinkRequest> requestRepository)
    {
        _requestRepository = requestRepository;
    }

    public async Task<string> CreateCodeAsync(PasskeyLinkRequest request)
    {
        var now = DateTime.UtcNow;
        await _requestRepository.DeleteAsync(item => item.ExpiresOnUtc <= now);

        var code = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        request.CodeHash = Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(code)));
        request.Nonce = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        request.CreatedOnUtc = now;
        request.ExpiresOnUtc = now.AddMinutes(10);
        await _requestRepository.InsertAsync(request, publishEvent: false);

        return code;
    }

    public async Task<SignedHandoff> RedeemCodeAsync(
        string code,
        int expectedStoreId,
        string signingSecret)
    {
        if (string.IsNullOrWhiteSpace(code) || code.Length is < 43 or > 256)
            return null;

        if (code.Any(character => !(character is >= 'A' and <= 'Z' or >= 'a' and <= 'z' or >= '0' and <= '9' or '-' or '_')))
            return null;

        byte[] decodedCode;
        try
        {
            decodedCode = WebEncoders.Base64UrlDecode(code);
        }
        catch (FormatException)
        {
            return null;
        }

        if (decodedCode.Length < 32)
            return null;

        var codeHash = Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(code)));
        var now = DateTime.UtcNow;
        var matches = await _requestRepository.GetAllAsync(query => query.Where(item =>
            item.CodeHash == codeHash && item.StoreId == expectedStoreId && item.ExpiresOnUtc > now));
        var request = matches.FirstOrDefault();
        if (request is null)
            return null;

        // This conditional database delete is atomic. Only one redemption can consume the row.
        var consumed = await _requestRepository.DeleteAsync(item =>
            item.Id == request.Id && item.CodeHash == codeHash
            && item.StoreId == expectedStoreId && item.ExpiresOnUtc > now);
        if (consumed != 1)
            return null;

        var handoffIssuedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var payload = new AccountLinkHandoff
        {
            Issuer = request.Issuer,
            Audience = request.Audience,
            Purpose = "nopcommerce-account-link",
            CustomerId = request.CustomerId,
            CustomerGuid = request.CustomerGuid,
            Email = request.Email,
            Username = request.Username,
            FirstName = request.FirstName,
            LastName = request.LastName,
            StoreId = request.StoreId,
            StoreUrl = request.StoreUrl,
            ReturnUrl = request.ReturnUrl,
            Nonce = request.Nonce,
            IssuedAt = handoffIssuedAt,
            ExpiresAt = handoffIssuedAt + 600
        };
        var handoff = WebEncoders.Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(
            payload, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
        var signature = WebEncoders.Base64UrlEncode(HMACSHA256.HashData(
            Encoding.UTF8.GetBytes(signingSecret), Encoding.ASCII.GetBytes(handoff)));

        return new SignedHandoff(handoff, signature);
    }

    public sealed record SignedHandoff(string Handoff, string Signature);

    private sealed class AccountLinkHandoff
    {
        public string Issuer { get; init; }
        public string Audience { get; init; }
        public string Purpose { get; init; }
        public int CustomerId { get; init; }
        public Guid CustomerGuid { get; init; }
        public string Email { get; init; }
        public string Username { get; init; }
        public string FirstName { get; init; }
        public string LastName { get; init; }
        public int StoreId { get; init; }
        public string StoreUrl { get; init; }
        public string ReturnUrl { get; init; }
        public string Nonce { get; init; }
        public long IssuedAt { get; init; }
        public long ExpiresAt { get; init; }
    }
}





