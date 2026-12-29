using FluentMigrator;
using Nop.Data;
using Nop.Data.Extensions;
using Nop.Data.Migrations;
using Nop.Plugin.Payments.Mpesa.Domain;

namespace Nop.Plugin.Payments.Mpesa.Data;

[NopMigration("2026-12-29 00:00:01", "Payments.Mpesa 5.10.1 passkey link handoff", MigrationProcessType.Update)]
public class PasskeyLinkUpdateMigration : MigrationBase
{
    public override void Up()
    {
        if (!DataSettingsManager.IsDatabaseInstalled())
            return;

        this.CreateTableIfNotExists<PasskeyLinkRequest>();
    }
    public override void Down() { }
}


