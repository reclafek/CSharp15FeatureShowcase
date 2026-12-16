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

### 03 – Collection Expression Arguments

**Project:** `03-CollectionWith`

Demonstrates C# 15 collection expression arguments using the `with(...)` syntax to configure collections during their creation, for example by specifying a comparer or initial capacity.

The examples demonstrate:
- Setting the initial capacity of a `List<T>` to reduce unnecessary resizing of its internal array.
- Configuring a `HashSet<T>` with `StringComparer.OrdinalIgnoreCase`.
- Using spread elements (`..`) to combine data from multiple collections.
- Handling case-insensitive role matching in an authorization scenario.

### 04 – Labeled Jumps

**Project:** `04-LabeledJumps`

Demonstrates labeled `break` and `continue` statements through a CSV import example with nested loops.

The example demonstrates:
- Assigning a label to an outer `foreach` loop.
- Using `continue` with a label to skip the current file and move to the next one.
- Using `break` with a label to exit a specific outer loop from inside a nested loop.
- Controlling a multi-level loop flow without additional Boolean flags.

### 05 – Extension Indexers

**Project:** `05-ExtensionIndexer`

Demonstrates C# 15 extension indexers by adding indexer access to the existing `ClaimsPrincipal` class without modifying its source code.

The example demonstrates:
- Defining an extension indexer using the `extension` block.
- Accessing user claims with indexer syntax (`user[claimType]`).
- Simplifying claim retrieval compared to repeated `FindFirst()` calls.
- Returning nullable values when a claim does not exist.

## Running the Examples

Open `CSharp15FeatureShowcase.slnx` in Visual Studio, select the desired project as the startup project, and run it.

Alternatively, navigate to the project directory and execute:

```bash
dotnet run
```

## Purpose

This repository is a practical reference for exploring modern C# language features through small, focused examples.