using FluentMigrator;
namespace Migrations;

[Migration(202612152300)]
public class _202612152300_AddImageUrlToCateogry : Migration
{
    public override void Up()
    {
        Alter.Table("Categories")
            .AddColumn("ImageUrl").AsString().Nullable();
    }

    public override void Down()
    {
        Delete.Column("ImageUrl").FromTable("Categories");
    }
}