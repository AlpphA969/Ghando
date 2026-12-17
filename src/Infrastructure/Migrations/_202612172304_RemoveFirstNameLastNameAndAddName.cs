using FluentMigrator;
namespace Migrations;
[Migration(202612172304)]
public class _202612172304_RemoveFirstNameLastNameAndAddName : Migration
{
    public override void Up()
    {
        Alter.Table("RequestForms").AddColumn("Name").AsString(100)
            .NotNullable();
        
        Delete.Column("FirstName").FromTable("RequestForms");
        Delete.Column("LastName").FromTable("RequestForms");
    }

    public override void Down()
    {
        Delete.Column("Name").FromTable("RequestForms");
        
        Alter.Table("RequestForms")
            .AddColumn("FirstName").AsString(100).Nullable()
            .AddColumn("LastName").AsString(100).Nullable();
    }
}