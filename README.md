# On-yeka Parking Spot — startup feature

This is a Windows Forms desktop project for `feature/startup`, based on the
RAD v5 appendix and startup/login mockups. The repository ZIP supplied for this
task contained only a README, so a project was created here.

## Your portion

- `Program.cs`: starts the application.
- `Control/StartupControl.cs`: calls the team's real database initializer.
- `Boundary/StartupForm.cs`: fixed-size startup popup, role selection, and failure state.
- `Boundary/Theme.cs`: shared visual styling and a simple parking symbol.

Customer and Employee open the corresponding login dialog. Back or closing
the dialog returns to selection; closing the startup popup exits the application.
The popup stays disabled until the database initializes successfully.

## Included integration support

`LoginControl.cs` (including `PasswordHasher`), `Account.cs`, `Ticket.cs`, and
`TicketList.cs` were extracted from the supplied RAD v5 appendix. `LoginForm`
calls that login controller. The stored account role determines the landing
screen regardless of which role was selected initially.

`MainMenu` is a small ticket-list screen for verifying the handoff. It records
logout with `DBConnector.saveLogout`; payment and ticket-editing screens are
not implemented on this branch. This does not represent the whole application.

`DBConnector.cs` retains the appendix's schema and public methods. The database
location was changed to `%LOCALAPPDATA%\OnYekaParking\garage.db`, and its folder
is created automatically. This avoids requiring write access to an install folder.
The optional `PARKINGGARAGE_DATA_DIR` environment variable overrides that location.

The appendix's Payment listing did not compile. `Entity/Payment.cs` repairs its
capitalization/exception syntax, removes a stray line, assigns phone/hours, and
provides `getHours()` as required by DBConnector. Its option field accepts a
nonblank value rather than the appendix's inconsistent debit/credit/applepay
restriction. Review this compatibility file with the Payment owner before merging.

No Form/Controller base classes were invented solely to imitate the diagrams.
UI inheritance uses Windows Forms' `Form`. Reconcile diagram naming and the final
team architecture separately. StartupForm is the mockup's StartupScreen under
the assignment's Form-suffix naming rule.

## Run with Visual Studio

Use Windows, Visual Studio with the .NET desktop development workload, and the
.NET 9 SDK. Open `ParkingGarage.csproj`, allow NuGet restore, then run.
The package `System.Data.SQLite.Core` version 1.0.119 is restored automatically.

## Run from VS Code or a terminal

Open this project folder, then run:

```powershell
dotnet run --project ParkingGarage.csproj -- --demo
```

Normal startup (without demo data):

```powershell
dotnet run --project ParkingGarage.csproj
```

Demo accounts, created only when `--demo` is supplied:

| Role | Username | Password |
| --- | --- | --- |
| Customer | demo.customer | ParkingDemo!2026 |
| Employee | demo.employee | ParkingDemo!2026 |

These are sample local accounts, not real credentials. Passwords are stored
using the appendix's salted PBKDF2 hashing code. Demo setup is repeatable and
does not overwrite an existing account or reset an existing password.

## Check the demo

1. Launch with `--demo`; wait for “Ready to sign in.”
2. Choose Customer, then Back; selection must reappear.
3. Choose Employee; its login heading must say Employee.
4. Enter incorrect credentials; an error must appear without opening a menu.
5. Sign in as demo.customer; the Customer menu should show one sample ticket.
6. Log out; the role-selection popup must reappear.
7. Sign in as demo.employee; verify Employee routing and logout.
8. Close the popup; the application must exit.

An automated integration check is included:

```powershell
dotnet run --project ParkingGarage.csproj -- --self-test
```

It uses a separate temporary database and writes a test-result file and UI previews
to a temporary `ParkingGarageCheck-...` folder. It does not alter the normal demo
database. Manual click-through is still recommended.

## GitHub handoff

Coordinate with the team before uploading: other branches may now contain a
project that did not exist in the supplied ZIP. Merge into that project rather
than creating two competing application entry points.

If `feature/startup` still contains only the README:

1. Switch GitHub to `feature/startup`.
2. Select Add file → Upload files.
3. Drag the contents of this project folder, preserving subfolders.
4. Commit to `feature/startup` with “Implement startup popup and login handoff.”
5. Create a pull request with base `main`, compare `feature/startup`.
6. Ask the database/login owners to review the integration files before merging.

Do not upload `bin`, `obj`, personal databases, or the separate demo executable
bundle. The source ZIP contains no generated build folders or databases.
