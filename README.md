# InventorySystemApp

Scaffold for InventorySystemApp using .NET 8 (ASP.NET Core API + .NET MAUI mobile) with SQLite and SignalR.

## Structure
- Inventory.API/       (ASP.NET Core Web API)
- Inventory.Mobile/    (.NET MAUI app)
- tests/Inventory.API.Tests/ (xUnit tests)
- docker-compose.yml
- .github/workflows/ci.yml

## Quick start (dev)
1. Open solution in Visual Studio 2022 (ensure .NET MAUI workload installed).
2. Build `Inventory.API` and run (it uses SQLite by default).
3. Open and run `Inventory.Mobile` on an emulator/device.
4. Run tests with `dotnet test tests/Inventory.API.Tests`.

