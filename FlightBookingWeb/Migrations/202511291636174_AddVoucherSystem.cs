namespace FlightBookingWeb.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddVoucherSystem : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UserVouchers",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        UserID = c.String(maxLength: 128),
                        VoucherID = c.Int(nullable: false),
                        IsUsed = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.AspNetUsers", t => t.UserID)
                .ForeignKey("dbo.Vouchers", t => t.VoucherID, cascadeDelete: true)
                .Index(t => t.UserID)
                .Index(t => t.VoucherID);
            
            CreateTable(
                "dbo.Vouchers",
                c => new
                    {
                        VoucherID = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 20),
                        Description = c.String(nullable: false),
                        DiscountValue = c.Int(nullable: false),
                        IsPercentage = c.Boolean(nullable: false),
                        MinOrderAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MaxDiscountAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ExpiryDate = c.DateTime(nullable: false),
                        Quantity = c.Int(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.VoucherID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.UserVouchers", "VoucherID", "dbo.Vouchers");
            DropForeignKey("dbo.UserVouchers", "UserID", "dbo.AspNetUsers");
            DropIndex("dbo.UserVouchers", new[] { "VoucherID" });
            DropIndex("dbo.UserVouchers", new[] { "UserID" });
            DropTable("dbo.Vouchers");
            DropTable("dbo.UserVouchers");
        }
    }
}
