# SmartHealthcare MVC

An enterprise-grade Healthcare and Clinic Management System built with **ASP.NET Core**, **Clean Architecture**, **Domain-Driven Design (DDD)**, and **CQRS (Command Query Responsibility Segregation)**.

---

## 🌟 Architecture Overview

The system strictly follows the **Clean Architecture** principles and the Dependency Inversion principle:

```
┌────────────────────────────────────────────────────────┐
│               SmartHealthcare.Presentation             │
│            (ASP.NET Core MVC, Razor, Views)            │
└───────────────────────────┬────────────────────────────┘
                            │
┌───────────────────────────▼────────────────────────────┐
│              SmartHealthcare.Application               │
│     (CQRS Commands & Queries, Handlers, Behaviors,     │
│        Validators, Domain Event Handlers, DTOs)        │
└─────────────┬────────────────────────────┬─────────────┘
              │                            │
┌─────────────▼───────────────┐ ┌──────────▼─────────────┐
│  SmartHealthcare.Domain     │ │SmartHealthcare.        │
│ (Entities, Value Objects,   │ │  Infrastructure        │
│  Domain Events, Exceptions, │ │(EF Core DbContext,     │
│  Aggregate Roots)           │ │ Repositories, Identity)│
└─────────────────────────────┘ └────────────────────────┘
```

### Core Architectural Patterns
- **Domain-Driven Design (DDD):** Rich domain entities (`Doctor`, `Patient`, `Appointment`) encapsulating business rules, invariants, and aggregate boundaries.
- **CQRS with MediatR:** Strict separation between state mutations (Commands) and read models (Queries).
- **Domain Events:** In-memory event publishing triggered on `SaveChangesAsync` via `IDomainEventDispatcher` and MediatR notifications.
- **Defensive & Explicit Security:** Role-based and resource-based authorization checks, defensive null-safe assertions, and unified error handling without sensitive role leakage.
- **Validation Pipeline:** Pre-execution request validation using FluentValidation pipeline behaviors.

---

## 🚀 Key Features

### 1. Appointment Management
- Book appointments with automated doctor slot duration calculation.
- Slot alignment checks and doctor availability validation.
- Overlapping appointment detection and conflict prevention.
- Status workflows: `Scheduled`, `Completed`, `Cancelled`, `NeedsRescheduling`, `NoShow`.
- Unified paged queries with filtering by doctor, patient, date range, and status.

### 2. Doctor & Schedule Management
- Doctor profile and credentials management restricted to system administrators.
- Flexible multi-shift scheduling per day (e.g., morning and evening non-overlapping shifts).
- Specific shift deletion by unique `ScheduleId`.
- Time-off scheduling with automated cancellation/rescheduling notifications for conflicting bookings.

### 3. Patient Management
- Patient registration, contact info, and medical history maintenance.
- Secure access control ensuring patients only access their own appointments and profiles.

### 4. Staff & Role-Based Access Control (RBAC)
- Built-in roles: `SuperAdmin`, `Admin`, `Doctor`, `Receptionist`, `Patient`.
- Staff account management and status activation/deactivation.

---

## 🛠️ Technology Stack

- **Framework:** .NET 10.0 (C# 13)
- **Web Layer:** ASP.NET Core MVC
- **Database & ORM:** Entity Framework Core (Code-First)
- **Mediator Pattern:** MediatR
- **Validation:** FluentValidation
- **Authentication:** ASP.NET Core Identity
- **Testing:** xUnit, FluentAssertions, Moq

---

## 📂 Project Structure

```text
src/
├── SmartHealthcare.Domain/          # Core entities, Value Objects, Domain Events
├── SmartHealthcare.Application/     # CQRS Commands, Queries, Handlers, Interfaces
├── SmartHealthcare.Infrastructure/  # EF Core, Identity, Persistence Repositories
└── SmartHealthcare.Presentation/    # MVC Controllers, ViewModels, Views, Program.cs

tests/
├── SmartHealthcare.Domain.UnitTests/       # Domain business logic tests
└── SmartHealthcare.Application.UnitTests/  # Command/Query handler and validator tests
```

---

## 🚦 Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB or full instance)

### Installation & Run

1. **Clone the repository:**
   ```bash
   git clone https://github.com/parniyan-Izady/SmartHealthcare-MVC.git
   cd "SmartHealthcare-MVC"
   ```

2. **Restore dependencies & Build:**
   ```bash
   dotnet restore
   dotnet build
   ```

3. **Database Migration:**
   Ensure your database connection string in `appsettings.json` is configured, then apply migrations:
   ```bash
   dotnet ef database update --project src/SmartHealthcare.Infrastructure --startup-project src/SmartHealthcare.Presentation
   ```

4. **Run the Application:**
   ```bash
   dotnet run --project src/SmartHealthcare.Presentation
   ```

5. **Run Tests:**
   ```bash
   dotnet test
   ```

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
