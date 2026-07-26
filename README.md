# Flight Booking Web System

> A full-stack ASP.NET MVC web application designed for searching, booking flight tickets, applying discount vouchers, and managing airline operations through a dedicated administrative panel.

---

## Features

### User Capabilities
* Account Authentication & Management: User registration, login, and profile management using ASP.NET Identity.
* Flight Search & Selection: Interactive interface to search flights by departure/destination airports, date, and schedule.
* Booking & Checkout: Shopping cart workflow for selecting seats, applying promotion vouchers, and processing online bookings.
* Notification System: User notifications regarding booking confirmations and promotional offers.

### Administrative Management
* Role-Based Access Control: Dedicated Admin Area for system administrators.
* Entity Management: Comprehensive CRUD functionality for Airlines, Airports, Flights, Bookings, Users, and Vouchers.
* Data Validation & Integrity: Server-side validation and database constraints to maintain transaction consistency.

---

## Tech Stack

* Framework: C# ASP.NET MVC 5
* ORM & Database: Entity Framework (Code-First), SQL Server
* Security: ASP.NET Identity
* Frontend: Razor Views, HTML5, CSS3, JavaScript, Bootstrap, jQuery
* Version Control & Tools: Git, GitHub, Visual Studio

---

## System Architecture & Database Design

* Architecture: Model-View-Controller (MVC) Pattern with separated Admin Area.
* Database Design: Relational database configured via Entity Framework Code-First Migrations, linking core entities (Airlines, Airports, Flights, Bookings, BookingDetails, Users, Vouchers) in compliance with Third Normal Form (3NF).

---

## Getting Started

### Prerequisites
* Visual Studio 2022 (with ASP.NET and web development workload).
* SQL Server Express / LocalDB instance running.
* .NET Framework 4.7.1 or higher.

### Installation and Setup

1. Clone the repository:
   ```bash
   git clone [https://github.com/RyanTran-825/SkykBooking_FW.git](https://github.com/RyanTran-825/SkykBooking_FW.git)
   cd SkykBooking_FW
2. Database Configuration:
Update the connection string in FlightBookingWeb/Web.config to match your local SQL Server instance:
   ```bash
   <connectionStrings>
     <add name="DefaultConnection" connectionString="Data Source=YOUR_SERVER_NAME;Initial Catalog=FlightBookingDb;Integrated Security=True" providerName="System.Data.SqlClient" />
   </connectionStrings>
3. Apply Database Migrations:
Open Package Manager Console in Visual Studio and execute:
    ```bash
    Update-Database
4. Run the Application:
Press F5 or click Start in Visual Studio to launch the application in your local browser.

### Authors
* Developer: Tran Nha Phuong (@RyanTran-825)
* Role: Full-stack Developer
