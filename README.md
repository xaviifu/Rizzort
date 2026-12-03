# Group 1 Rizzort Pool Resort – Booking and Reservation System (C# Windows Forms)

One-sentence purpose: lets resort staff sign in, book a package and cottage for a guest, print the receipt, and manage saved reservations.

## How to run
1. Install **SQL Server Express** (with SQL Server Management Studio, SSMS, to view the data) and make sure the SQL Server (SQLEXPRESS) service is running.
2. Install Visual Studio 2022 (17.10 or newer) with the ".NET desktop development" workload, or the .NET 8 SDK.
3. Open `Rizzort.slnx` (or `Rizzort.csproj`). NuGet restores `Microsoft.Data.SqlClient` automatically (needs internet once).
4. Press F5. The app creates the database `RizzortDB` and its tables on the first start.
5. Sign in with `admin` / `admin123`, or click "Create account".
