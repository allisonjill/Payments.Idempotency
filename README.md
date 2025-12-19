\# Payments.Idempotency



A minimal .NET 9 Web API demonstrating an idempotency pattern for payment workflows.



\## Purpose

This service is intended as a demo project to show how idempotent request handling

can be implemented in a modern .NET microservice.



\## Tech

\- .NET 9

\- ASP.NET Core Minimal API

\- OpenAPI (spec generation only; no UI yet)

\- xUnit (tests)



\## Structure

\- src/Payments.Idempotency.Api – API project

\- tests/Payments.Idempotency.Tests – tests



\## Run locally



From the repository root:



```powershell

dotnet run --project .\\src\\Payments.Idempotency.Api



