using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.Payments.Mpesa.Domain;

namespace Nop.Plugin.Payments.Mpesa.Data;

public class PasskeyLinkRequestBuilder : NopEntityBuilder<PasskeyLinkRequest>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(PasskeyLinkRequest.CodeHash)).AsString(64).NotNullable().Unique()
            .WithColumn(nameof(PasskeyLinkRequest.CustomerId)).AsInt32().NotNullable()
            .WithColumn(nameof(PasskeyLinkRequest.CustomerGuid)).AsGuid().NotNullable()
            .WithColumn(nameof(PasskeyLinkRequest.Email)).AsString(255).Nullable()
            .WithColumn(nameof(PasskeyLinkRequest.Username)).AsString(255).Nullable()
            .WithColumn(nameof(PasskeyLinkRequest.FirstName)).AsString(100).Nullable()
            .WithColumn(nameof(PasskeyLinkRequest.LastName)).AsString(100).Nullable()
            .WithColumn(nameof(PasskeyLinkRequest.StoreId)).AsInt32().NotNullable()
            .WithColumn(nameof(PasskeyLinkRequest.Issuer)).AsString(500).NotNullable()
            .WithColumn(nameof(PasskeyLinkRequest.Audience)).AsString(500).NotNullable()
            .WithColumn(nameof(PasskeyLinkRequest.StoreUrl)).AsString(1000).NotNullable()
            .WithColumn(nameof(PasskeyLinkRequest.ReturnUrl)).AsString(1000).NotNullable()
            .WithColumn(nameof(PasskeyLinkRequest.Nonce)).AsString(64).NotNullable().Unique()
            .WithColumn(nameof(PasskeyLinkRequest.CreatedOnUtc)).AsDateTime2().NotNullable()
            .WithColumn(nameof(PasskeyLinkRequest.ExpiresOnUtc)).AsDateTime2().NotNullable().Indexed();
    }
}
