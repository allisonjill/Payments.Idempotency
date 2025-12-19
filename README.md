# Payments Idempotency Demo

This project demonstrates a clean, testable implementation of **idempotent payment processing** using **ASP.NET Core (.NET 9)**, SOLID principles, and unit testing.

The goal of this project is not to be a full payment system, but to clearly show:
- how idempotency can be implemented correctly
- how responsibilities are separated and testable
- how behavior is validated via unit tests
- how OpenAPI can be used without Swagger UI

---

## Key Concepts Demonstrated

- **Idempotent request handling**
  - Repeated requests with the same idempotency key return the same result
  - Prevents double-processing or double-charging
- **SOLID design**
  - Clear separation between orchestration, validation, idempotency storage, and infrastructure
- **Deterministic unit tests**
  - Fakes used for time and ID generation
  - No reliance on system clock or randomness
- **Minimal API + OpenAPI**
  - OpenAPI contract is generated automatically
  - Swagger UI is intentionally **not included**

---

## Why No Swagger UI?

This project uses **OpenAPI generation only**, without Swagger UI.

OpenAPI provides the **API contract** (schemas, endpoints, request/response shapes), which can be consumed by:
- client SDK generators
- Postman / Insomnia
- API gateways
- documentation tooling

Swagger UI is just one optional viewer for OpenAPI.  
For this demo, interaction is intentionally done via **unit tests** and **curl/CLI examples** to keep the surface area minimal and focused.

The OpenAPI document is available at:
/openapi/v1.json

## Running the API

From the repository root:
```
dotnet run --project src/Payments.Idempotency.Api
```
From Powershell:
```
curl -X POST http://localhost:5015/payments \
  -H "Content-Type: application/json" \
  -d '{
    "idempotencyKey": "abc-123",
    "accountId": "acct1",
    "amount": 10.25,
    "paymentMethod": "CreditCard"
  }'
```

## Running Unit Tests
dotnet test

