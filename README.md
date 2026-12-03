# Rizzort Pool Resort – Booking and Reservation System (C# Windows Forms)

One-sentence purpose: lets resort staff sign in, book a package and cottage for a guest, print the receipt, and manage saved reservations.

## How to run
1. Install **SQL Server Express** (with SQL Server Management Studio, SSMS, to view the data) and make sure the SQL Server (SQLEXPRESS) service is running.
2. Install Visual Studio 2022 (17.10 or newer) with the ".NET desktop development" workload, or the .NET 8 SDK.
3. Open `Rizzort.slnx` (or `Rizzort.csproj`). NuGet restores `Microsoft.Data.SqlClient` automatically (needs internet once).
4. Press F5. The app creates the database `RizzortDB` and its tables on the first start.
5. Sign in with `admin` / `admin123`, or click "Create account".

### Which SQL Server does it use?
`Data/DatabaseHelper.cs` tries these servers in order and uses the first one that answers (Windows Authentication):
1. `DESKTOP-Q4MSEPV\SQLEXPRESS` (the demo laptop)
2. `.\SQLEXPRESS` (SQL Server Express on the PC running the app)
3. `(localdb)\MSSQLLocalDB` (Visual Studio LocalDB)

To use a different server, change the `ServerCandidates` list at the top of that file.

### Viewing the data in SSMS
Connect to the server, expand Databases > RizzortDB > Tables. Tables: `dbo.Users` and `dbo.Bookings`.
`Database/schema.sql` is the same script the app runs; you can also run it manually in SSMS.
Note: each computer's SQL Server keeps its own data, so bookings made on your PC do not appear on the demo laptop.

## Features (guidelines section 03)
| Feature | Where |
|---|---|
| Sign in / create account (hashed passwords, stored in the database) | LoginForm, RegisterForm, UserRepository |
| Booking transaction: package, date, cottage, guests, guest details, Cash/Card, saved to the database | HomeForm, BookingService, BookingRepository |
| Receipt and print | ReceiptForm |
| Record management with CRUD (view, edit, delete) | ReservationsForm, EditBookingForm |
| Search and history (All / Upcoming / Past) | ReservationsForm, BookingRepository.Search |
| Notifications (reservations in the next 7 days) | HomeForm bell button |

CRUD: Create = Cash/Card button, Read = My Reservations, Update = Edit, Delete = Delete.
Data stays in SQL Server after closing and reopening the app.

## OOP map (guidelines section 04)
| Concept | Example |
|---|---|
| Classes (more than 3) | Booking, User, PricedItem, Package, Cottage, ResortCatalog, BookingService, BookingRepository, UserRepository, DatabaseHelper, InputValidator, PasswordHasher |
| Encapsulation | `Booking` keeps private fields; setters validate (name, email, mobile, payment); `ChangeStay()` checks capacity and recomputes fees |
| Constructors and methods | `Booking(...)`, `Package(...)`, `Cottage(...)`; rules are in `BookingService`, not in button clicks |
| Inheritance | `Package` and `Cottage` inherit from the abstract class `PricedItem` |
| Polymorphism | `ComputeCost()` is overridden: Package = rate x guests, Cottage = flat per day. `BookingService.CalculateTotal` loops over `PricedItem[]` |
| Interface | `IRepository<T>` is implemented by `BookingRepository` |
| Organized structure | Models / Data / Services / Helpers folders; forms only handle the screen |

## Manual test cases
| # | Steps | Expected |
|---|---|---|
| 1 | Sign in with wrong password | "Incorrect username or password." |
| 2 | Create account, then sign in with it | Works; header shows the new name |
| 3 | Book with empty/invalid email or mobile | Error message, field turns red |
| 4 | Book with 3 guests, Family Cottage, Day Tour | Total shows ₱3,150 |
| 5 | Choose Cash, close the receipt, close the app, open it again | Booking still in My Reservations |
| 6 | Search a guest name or reference | Table filters while typing |
| 7 | Edit guests/cottage | Total recomputes; saved after reopening |
| 8 | Put more guests than the cottage fits | Blocked (limit shown) |
| 9 | Delete a reservation | Asks to confirm; row disappears and stays gone |
| 10 | Click the profile in the header | Asks to sign out and returns to login |

## Group roles (fill in)
| Member | Role | Module owned |
|---|---|---|
| | 1 Group Leader & Integrator | |
| | 2 UI / Windows Forms Developer | |
| | 3 OOP & Feature Developer | |
| | 4 Database Developer | |
| | 5 QA & Documentation (5-member groups) | |

## Report
`Report/Rizzort_Project_Report.pdf` is the draft PDF report. Fill in the group number, member names, test results, and screenshots.
