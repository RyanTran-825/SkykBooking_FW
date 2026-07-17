namespace FlightBookingWeb.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddImageUrlToFlight : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Flights", "ImageUrl", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Flights", "ImageUrl");
        }
    }
}
