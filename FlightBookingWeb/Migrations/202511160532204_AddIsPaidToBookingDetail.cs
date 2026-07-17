namespace FlightBookingWeb.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddIsPaidToBookingDetail : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.BookingDetails", "IsPaid", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.BookingDetails", "IsPaid");
        }
    }
}
