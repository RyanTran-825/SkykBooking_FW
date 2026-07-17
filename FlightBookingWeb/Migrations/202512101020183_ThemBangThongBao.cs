namespace FlightBookingWeb.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ThemBangThongBao : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Notifications",
                c => new
                    {
                        NotificationID = c.Int(nullable: false, identity: true),
                        UserID = c.String(maxLength: 128),
                        Title = c.String(),
                        Message = c.String(),
                        CreatedAt = c.DateTime(nullable: false),
                        IsRead = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.NotificationID)
                .ForeignKey("dbo.AspNetUsers", t => t.UserID)
                .Index(t => t.UserID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Notifications", "UserID", "dbo.AspNetUsers");
            DropIndex("dbo.Notifications", new[] { "UserID" });
            DropTable("dbo.Notifications");
        }
    }
}
