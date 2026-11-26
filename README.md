# Unit Testing Study

A small ASP.NET Core Web API for managing vehicles, built to practise unit testing in C#.

The API (`CustomAPI`) has a `VehiclesController` with create, read, update and delete endpoints. It sits on an `IVehicleRepository` interface with two implementations: an in-memory one and an Entity Framework Core / SQLite one. `CustomAPI.Tests` holds the xUnit test suite.

## Running the tests

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/Mstracey2/UnitTestingStudy.git
cd UnitTestingStudy
dotnet test
```

To run the API itself:

```bash
dotnet run --project CustomAPI
```

The API stores vehicles in a SQLite database, `vehicles.db`. It creates the database and applies the migrations on startup, so no extra setup is needed. The endpoints are under `/api/vehicles`. You can call them from `CustomAPI/CustomAPI.http`.

## What I practised

- **Test-driven development (TDD).** I wrote each test before the code it covers, saw it fail, then wrote just enough to make it pass.
- **Mocking with Moq.** The controller tests replace the repository with a mock, so they test only the controller's logic (status codes, validation, what it returns). `Verify` checks how the controller calls the repository. For example, a vehicle with a negative price is never saved.
- **Given / When / Then.** Every test has the same three parts: set up the situation, do one action, check the result.
- **Testing the data layer.** `SqlVehicleRepositoryTests` runs the real EF Core repository against an in-memory SQLite database. These tests cover what the mocks can't, such as whether a delete actually removes the row. `VehicleRepositoryTests` covers the in-memory repository the same way.
- **Edge cases.** Tests cover the not-found paths, null input, duplicate keys and price boundaries. An xUnit `[Theory]` runs several negative prices through one test, and a price of zero is allowed.

## Project structure

```
CustomAPI/
  Controllers/VehiclesController.cs   API endpoints
  Repositories/                       IVehicleRepository, in-memory and SQLite implementations
  Data/AppDbContext.cs                EF Core context
  Migrations/                         EF Core migrations
CustomAPI.Tests/
  VehicleControllerTests.cs           controller tests (Moq)
  SqlVehicleRepositoryTests.cs        SQLite repository tests (in-memory SQLite)
  VehicleRepositoryTests.cs           in-memory repository tests
```
