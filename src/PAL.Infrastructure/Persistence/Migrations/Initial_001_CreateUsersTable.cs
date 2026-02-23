using FluentMigrator;

namespace PAL.Infrastructure.Persistence.Migrations;

[Migration(202602230001)]
public sealed class Initial001CreateUsersTable : Migration
{
    public override void Up()
    {
        Create.Table("Users")
            .InSchema("dbo")
            .WithColumn("Id").AsInt32().PrimaryKey().Identity()
            .WithColumn("FirstName").AsString(100).NotNullable()
            .WithColumn("LastName").AsString(100).NotNullable()
            .WithColumn("Email").AsString(320).NotNullable().Unique()
            .WithColumn("CreatedAtUtc").AsDateTime2().NotNullable();
    }

    public override void Down()
    {
        Delete.Table("Users").InSchema("dbo");
    }
}
