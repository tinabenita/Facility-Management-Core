# Facility Management Core

A comprehensive C# solution for managing facility operations, built with a clean architecture approach using domain-driven design principles.

## Overview

Facility Management Core (FEM) is an enterprise-grade application designed to streamline facility management operations. The solution follows a layered architecture pattern with clear separation of concerns, making it maintainable, testable, and scalable.

## Project Structure

The solution is organized into the following projects:

### Core Layers

- **FEM.Core.FacilityManagement.Api** - REST API entry point for the application. Handles HTTP requests and responses.

- **FEM.Core.FacilityManagement.Application** - Application layer containing business logic, use cases, and orchestration. Bridges the API and domain layers.

- **FEM.Core.FacilityManagement.Domain** - Domain layer containing core business entities, value objects, and business rules. This is the heart of the application.

- **FEM.Core.FacilityManagement.Infrastructure** - Infrastructure layer handling data persistence, external integrations, and cross-cutting concerns.

### Testing

- **FEM.Core.FacilityManagement.Domain.Test** - Unit tests for domain logic and business rules.

- **FEM.Core.FacilityManagement.Application.Test** - Unit tests for application layer logic and use cases.

## Architecture

The solution implements a clean architecture approach with the following principles:

- **Separation of Concerns** - Each layer has a distinct responsibility
- **Dependency Inversion** - High-level modules do not depend on low-level modules
- **Domain-Driven Design** - Business logic is centered in the domain layer
- **Testability** - Each layer can be tested independently
- **Maintainability** - Clear boundaries make the codebase easier to understand and modify

### Layer Dependencies

```
API -> Application -> Domain
      Infrastructure -> Domain
```

## Getting Started

### Prerequisites

- .NET 7.0 or higher
- Visual Studio 2022 (recommended) or any C# IDE
- Git

### Building the Solution

1. Clone the repository:
```bash
git clone https://github.com/tinabenita/Facility-Management-Core.git
cd Facility-Management-Core
```

2. Open the solution file in Visual Studio:
```bash
FEM.Core.FacilityManagement.sln
```

3. Build the solution:
```bash
dotnet build
```

### Running Tests

Execute all tests:
```bash
dotnet test
```

Run specific test project:
```bash
dotnet test FEM.Core.FacilityManagement.Domain.Test
dotnet test FEM.Core.FacilityManagement.Application.Test
```

## Technology Stack

- **Language** - C#
- **Framework** - .NET
- **Architecture Pattern** - Clean Architecture with DDD
- **Testing** - Unit Tests (specific frameworks configured in test projects)
