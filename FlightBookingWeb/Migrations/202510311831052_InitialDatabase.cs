namespace FlightBookingWeb.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialDatabase : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Airlines",
                c => new
                    {
                        AirlineID = c.Int(nullable: false, identity: true),
                        AirlineName = c.String(nullable: false, maxLength: 100),
                        LogoUrl = c.String(),
                    })
                .PrimaryKey(t => t.AirlineID);
            
            CreateTable(
                "dbo.Airports",
                c => new
                    {
                        AirportID = c.Int(nullable: false, identity: true),
                        AirportName = c.String(nullable: false, maxLength: 100),
                        City = c.String(nullable: false, maxLength: 100),
                        IataCode = c.String(nullable: false, maxLength: 3),
                    })
                .PrimaryKey(t => t.AirportID);
            
            CreateTable(
                "dbo.BookingDetails",
                c => new
                    {
                        BookingDetailID = c.Int(nullable: false, identity: true),
                        BookingID = c.Int(nullable: false),
                        FlightID = c.Int(nullable: false),
                        Quantity = c.Int(nullable: false),
                        UnitPrice = c.Single(nullable: false),
                    })
                .PrimaryKey(t => t.BookingDetailID)
                .ForeignKey("dbo.Bookings", t => t.BookingID, cascadeDelete: true)
                .ForeignKey("dbo.Flights", t => t.FlightID, cascadeDelete: true)
                .Index(t => t.BookingID)
                .Index(t => t.FlightID);
            
            CreateTable(
                "dbo.Bookings",
                c => new
                    {
                        BookingID = c.Int(nullable: false, identity: true),
                        UserID = c.String(nullable: false, maxLength: 128),
                        BookingDate = c.DateTime(nullable: false),
                        TotalPrice = c.Single(nullable: false),
                        Status = c.String(maxLength: 50),
                    })
                .PrimaryKey(t => t.BookingID)
                .ForeignKey("dbo.AspNetUsers", t => t.UserID, cascadeDelete: true)
                .Index(t => t.UserID);
            
            CreateTable(
                "dbo.AspNetUsers",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Email = c.String(maxLength: 256),
                        EmailConfirmed = c.Boolean(nullable: false),
                        PasswordHash = c.String(),
                        SecurityStamp = c.String(),
                        PhoneNumber = c.String(),
                        PhoneNumberConfirmed = c.Boolean(nullable: false),
                        TwoFactorEnabled = c.Boolean(nullable: false),
                        LockoutEndDateUtc = c.DateTime(),
                        LockoutEnabled = c.Boolean(nullable: false),
                        AccessFailedCount = c.Int(nullable: false),
                        UserName = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.UserName, unique: true, name: "UserNameIndex");
            
            CreateTable(
                "dbo.AspNetUserClaims",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        ClaimType = c.String(),
                        ClaimValue = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.AspNetUserLogins",
                c => new
                    {
                        LoginProvider = c.String(nullable: false, maxLength: 128),
                        ProviderKey = c.String(nullable: false, maxLength: 128),
                        UserId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.LoginProvider, t.ProviderKey, t.UserId })
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.AspNetUserRoles",
                c => new
                    {
                        UserId = c.String(nullable: false, maxLength: 128),
                        RoleId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.UserId, t.RoleId })
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetRoles", t => t.RoleId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.RoleId);
            
            CreateTable(
                "dbo.Flights",
                c => new
                    {
                        FlightID = c.Int(nullable: false, identity: true),
                        FlightNumber = c.String(nullable: false, maxLength: 20),
                        DepartureAirportID = c.Int(nullable: false),
                        ArrivalAirportID = c.Int(nullable: false),
                        AirlineID = c.Int(nullable: false),
                        DepartureTime = c.DateTime(nullable: false),
                        ArrivalTime = c.DateTime(nullable: false),
                        Price = c.Single(nullable: false),
                        AvailableSeats = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.FlightID)
                .ForeignKey("dbo.Airlines", t => t.AirlineID, cascadeDelete: true)
                .ForeignKey("dbo.Airports", t => t.ArrivalAirportID)
                .ForeignKey("dbo.Airports", t => t.DepartureAirportID)
                .Index(t => t.DepartureAirportID)
                .Index(t => t.ArrivalAirportID)
                .Index(t => t.AirlineID);
            
            CreateTable(
                "dbo.AspNetRoles",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Name = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "RoleNameIndex");
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AspNetUserRoles", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.BookingDetails", "FlightID", "dbo.Flights");
            DropForeignKey("dbo.Flights", "DepartureAirportID", "dbo.Airports");
            DropForeignKey("dbo.Flights", "ArrivalAirportID", "dbo.Airports");
            DropForeignKey("dbo.Flights", "AirlineID", "dbo.Airlines");
            DropForeignKey("dbo.Bookings", "UserID", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserRoles", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserLogins", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserClaims", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.BookingDetails", "BookingID", "dbo.Bookings");
            DropIndex("dbo.AspNetRoles", "RoleNameIndex");
            DropIndex("dbo.Flights", new[] { "AirlineID" });
            DropIndex("dbo.Flights", new[] { "ArrivalAirportID" });
            DropIndex("dbo.Flights", new[] { "DepartureAirportID" });
            DropIndex("dbo.AspNetUserRoles", new[] { "RoleId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "UserId" });
            DropIndex("dbo.AspNetUserLogins", new[] { "UserId" });
            DropIndex("dbo.AspNetUserClaims", new[] { "UserId" });
            DropIndex("dbo.AspNetUsers", "UserNameIndex");
            DropIndex("dbo.Bookings", new[] { "UserID" });
            DropIndex("dbo.BookingDetails", new[] { "FlightID" });
            DropIndex("dbo.BookingDetails", new[] { "BookingID" });
            DropTable("dbo.AspNetRoles");
            DropTable("dbo.Flights");
            DropTable("dbo.AspNetUserRoles");
            DropTable("dbo.AspNetUserLogins");
            DropTable("dbo.AspNetUserClaims");
            DropTable("dbo.AspNetUsers");
            DropTable("dbo.Bookings");
            DropTable("dbo.BookingDetails");
            DropTable("dbo.Airports");
            DropTable("dbo.Airlines");
        }
    }
}
