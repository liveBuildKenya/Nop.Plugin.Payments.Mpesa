using Nop.Core;

namespace Nop.Plugin.Payments.Mpesa.Domain;

/// <summary>
/// Short lived account-link context that Pulse can redeem once.
/// </summary>
public class PasskeyLinkRequest : BaseEntity
{
    public string CodeHash { get; set; }
    public int CustomerId { get; set; }
    public Guid CustomerGuid { get; set; }
    public string Email { get; set; }
    public string Username { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int StoreId { get; set; }
    public string Issuer { get; set; }
    public string Audience { get; set; }
    public string StoreUrl { get; set; }
    public string ReturnUrl { get; set; }
    public string Nonce { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public DateTime ExpiresOnUtc { get; set; }
}
