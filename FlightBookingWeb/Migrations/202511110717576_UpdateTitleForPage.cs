namespace FlightBookingWeb.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateTitleForPage : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Bookings", "TotalPrice", c => c.Double(nullable: false));
            AlterColumn("dbo.Flights", "Price", c => c.Double(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Flights", "Price", c => c.Single(nullable: false));
            AlterColumn("dbo.Bookings", "TotalPrice", c => c.Single(nullable: false));
        }
    }
}
