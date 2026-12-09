# PG & Hostel Locator

A modern Windows Desktop Application built with **C# (WPF XAML)** and **Microsoft SQL Server** designed to connect students searching for verified Paying Guest (PG) accommodations and hostels with property owners in Varanasi.

---

## Key Features

### Student Portal
* **Smart Search & Multi-Criteria Filtering:** Search properties by name, locality (Lanka, Durgakund, Sigra, Bhelupur), gender category (Boys PG, Girls PG, Co-ed Hostel), room climate (AC vs. Non-AC), budget slabs, and live room availability.
* **Saved Stays & Side-by-Side Comparison:** Bookmark shortlisted accommodations and compare monthly rent, room area (sq. ft.), AC availability, Wi-Fi, meals, RO water, CCTV, and power backup with an automated best-value recommendation.
* **Direct Booking Inquiries:** View full property details, owner contact info, and submit room booking requests with real-time status tracking (`Pending`, `Approved`, `Rejected`).
* **Glassmorphism Student Profile:** Frosted-glass profile card with circular photo upload (`Ellipse` + `ImageBrush`), college/university details, course & year, and persistent SQL Server storage.

### Owner Portal
* **Portfolio Overview & Live Stats:** Track total properties, vacant properties, full properties, and overall room occupancy percentage in real time.
* **Property Management (CRUD):** Add, edit, or delete PG and hostel listings with multiple property photos, room types, amenities, and one-click `+` / `-` vacant room adjustments.
* **Hostelova-Inspired "My Properties" Grid:** Dedicated visual card grid with a hero search banner and quick `Edit` / `Delete` actions.
* **Booking Request Approval Workflow:** Review incoming student inquiries with student contact details and approve or reject requests directly.
* **Dark Obsidian Glassmorphism Profile:** Smoked dark frosted-glass profile card with circular avatar upload synced to both the profile view and navigation sidebar.

---

## Tech Stack

* **Frontend / UI:** C#, WPF (Windows Presentation Foundation), XAML
* **Backend & Data Access:** .NET, ADO.NET (`Microsoft.Data.SqlClient`)
* **Database:** Microsoft SQL Server (`PGHostelLocatorDB`)
* **IDE & Version Control:** Visual Studio, Git & GitHub

---

## Database Schema (`PGHostelLocatorDB`)

The application uses a normalized relational schema in SQL Server:
* `dbo.Users` — Stores Student and Owner accounts (`UserId`, `FullName`, `Email`, `Phone`, `PasswordHash`, `UserType`, `CollegeName`, `CourseYear`, `ProfileImagePath`).
* `dbo.Properties` — Stores PG/Hostel listings, locality, address, gender category, room area, and starting rent.
* `dbo.Rooms` — Tracks room sharing types, AC/Non-AC classification, total rooms, and live vacant room counts.
* `dbo.Facilities` & `dbo.PropertyFacilities` — Many-to-many mapping for amenities (`Wi-Fi`, `Meals`, `Laundry`, `RO Water`, `Power Backup`, `Parking`, `CCTV`).
* `dbo.PropertyImages` — Stores uploaded property photo paths and primary thumbnail flags.
* `dbo.BookingRequests` — Tracks student accommodation inquiries and owner approval status.

---

## Setup & Installation

### 1. Prerequisites
* Windows 10 / 11
* Visual Studio 2022 (with **.NET Desktop Development** workload)
* Microsoft SQL Server & SQL Server Management Studio (SSMS)

### 2. Database Configuration
1. Open **SSMS** and connect to your local SQL Server instance (`localhost`).
2. Run the database schema and seed script to create `PGHostelLocatorDB`, its tables, and sample data.
3. Verify the connection string in `App.config` or `DatabaseHelper.cs`:
   ```xml
   <connectionStrings>
     <add name="PGHostelDB"
          connectionString="Server=localhost;Database=PGHostelLocatorDB;Trusted_Connection=True;TrustServerCertificate=True;"
          providerName="Microsoft.Data.SqlClient" />
   </connectionStrings>