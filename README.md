# C# 15 Feature Showcase

Practical examples of selected **C# 15 language features**, implemented as independent .NET console applications.

Each project focuses on one feature and provides a minimal, runnable example.

## Requirements

- .NET 11 SDK
- Visual Studio 2026 or another compatible .NET development environment

## Implemented Features

### 01 – Union Types

**Project:** `01-Unions`

Demonstrates union types through a payment authorization example with three possible outcomes:

- `Approved` – payment successfully authorized.
- `Declined` – payment rejected.
- `RequiresThreeDs` – additional 3D Secure authentication required.

The example demonstrates:
- Defining a union type with explicitly declared alternatives.
- Returning a union type from a method.
- Pattern matching with `switch` expressions.
- Mapping union alternatives to HTTP responses.

### 02 – Closed Hierarchies

**Project:** `02-ClosedHierarchies`

Demonstrates closed class hierarchies through a subscription management example with four possible states:

- `Trial` – subscription is in a trial period.
- `Active` – subscription is active.
- `PastDue` – payment is overdue.
- `Cancelled` – subscription has been cancelled.

The example demonstrates:
- Defining a closed base record.
- Restricting direct derived types.
- Using exhaustive pattern matching with `switch` expressions.
- Implementing different business actions and customer messages for each state.

## Running the Examples

Open `CSharp15FeatureShowcase.slnx` in Visual Studio, select the desired project as the startup project, and run it.

Alternatively, navigate to the project directory and execute:

```bash
dotnet run
```

## Purpose

This repository is a practical reference for exploring modern C# language features through small, focused examples.