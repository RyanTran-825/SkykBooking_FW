namespace FlightBookingWeb.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdatePromoForFlight : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Flights", "Promotion", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Flights", "Promotion");
        }
    }
}
