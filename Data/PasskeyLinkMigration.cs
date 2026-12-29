using FluentMigrator;
using Nop.Data.Extensions;
using Nop.Data.Migrations;
using Nop.Plugin.Payments.Mpesa.Domain;

namespace Nop.Plugin.Payments.Mpesa.Data;

[NopMigration("2026-12-29 00:00:00", "Payments.Mpesa passkey link handoff", MigrationProcessType.Installation)]
public class PasskeyLinkMigration : Migration
{
    public override void Up()
    {
        this.CreateTableIfNotExists<PasskeyLinkRequest>();
    }

    public override void Down()
    {
        this.DeleteTableIfExists<PasskeyLinkRequest>();
    }
}
