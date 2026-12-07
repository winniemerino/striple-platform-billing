# Stripe Payments Platform - Billing Bounded Context

## Project Description
This project is a RESTful API built with .NET 10 and C# implementing Domain-Driven Design (DDD) principles and CQRS pattern for processing payments within the **Billing Bounded Context**.

It handles:
- Creating payment transactions (`/api/v1/payment-transactions`).
- Validating account eligibility and currency invariance via an Anti-Corruption Layer (ACL).
- Publishing asynchronous integration events (`PaymentRegisteredEvent` and `HighValueAlertEvent`).
- Internationalization (i18n) support (EN/ES).
- Automatic audit fields (`CreatedAt`, `UpdatedAt`).

## Author
- **Author**: Student (U201621873)
- **Course**: Web Applications - 1ASI0730