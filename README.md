# Startup feature only

This branch contains the startup popup, Customer/Employee selection, styling,
and startup orchestration. It contains no database connector, entity classes,
payment code, or login implementation.

Extract the source ZIP and double-click Run Demo.cmd. Requires the .NET 9 SDK
with Windows desktop support. The role buttons display a handoff message so
the startup feature can be tested without another teammate's implementation.
This is a startup preview, not an authenticated application.

## Test your contribution

1. Run Demo.cmd: selection popup appears with the preview notice.
2. Click Customer: the message says Customer selected. OK returns to selection.
3. Click Employee: the message says Employee selected. OK returns to selection.
4. Close the window: the app exits.

## Team integration

StartupControl accepts two callbacks, supplied by the application host.
In Program.cs, replace the preview callbacks with the team's database and login:

```csharp
StartupControl control = new StartupControl(
    () => ParkingGarage.DBconnector.DBConnector.InitializeDB(),
    (owner, role) =>
    {
        using (var login = new LoginForm(role))
            login.ShowDialog(owner);
    });
```

The LoginForm name/constructor above is an example; use the actual authentication
branch interface. Change StartupForm's demo flag to false after connecting it.
Database initialization failure disables both role buttons and displays an error.
Authentication must use the stored account role, not trust the selected role.

This design lets the startup owner complete their feature without implementing
or replacing the other teammates' classes.
