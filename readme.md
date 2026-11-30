# SoldTwice

A multi-organizer ticketing API built with ASP.NET Core, designed as an **application security lab**.

> ⚠️ **Warning**: this project will contain intentionally vulnerable code, for training and demonstration purposes.

## Goal

Show the full cycle of an application security audit on a realistic business API: find vulnerabilities, exploit them, then fix them in the code, with tests proving each fix.

## Current status

- ✅ CRUD for events, organizers, promo codes and ticket categories
- ✅ Input/output DTOs with validation, nested resources scoped to their parent
- ✅ Integration tests (WebApplicationFactory + Testcontainers) running in CI
- 🚧 JWT authentication and authorization
- 🔜 Orders, simulated payment and ticket scanning
- 🔜 `vulnerable` branch, exploits and fixes

## Data model

![Data model](docs/mcd/soldtwice.png)

## Stack

- .NET 10, ASP.NET Core Web API
- EF Core + SQL Server (Docker)
- xUnit, WebApplicationFactory, Testcontainers
- GitHub Actions (build, tests, gitleaks)



