# Blazor Ejercicio - Project Overview

This is a Blazor Web App (Interactive Server Mode) built with .NET 10.0. The application manages a list of clients, storing data in a local JSON file.

## Architecture & Technology Stack

- **Framework:** .NET 10.0 (ASP.NET Core / Blazor)
- **Render Mode:** Interactive Server
- **Data Persistence:** JSON file-based storage (`clientes.json`)
- **Key Components:**
  - `Models/Cliente.cs`: Data model for clients with validation attributes.
  - `Services/ClienteService.cs`: Service for full CRUD operations (Create, Read, Update, Delete) using JSON persistence.
  - `Components/Pages/Home.razor`: Dashboard with summary statistics and quick links.
  - `Components/Pages/ClientesIngresar.razor`: Modernized form for registering new clients.
  - `Components/Pages/ClientesListar.razor`: Advanced client list with search, edit modals, and delete confirmations.

## Features
- **Full CRUD:** Create, Read, Update, and Delete clients.
- **Search & Filtering:** Real-time search in the client list.
- **Interactive UI:** Modals for editing and deleting, with feedback animations and spinners.
- **Modern Dashboard:** Overview of total clients and recent registrations.

## Building and Running

### Prerequisites
- .NET 10 SDK or higher.

### Commands

- **Run the project:**
  ```powershell
  dotnet run
  ```
  The application will typically be available at `http://localhost:5000` or `https://localhost:5001`.

- **Build the project:**
  ```powershell
  dotnet build
  ```

- **Restore dependencies:**
  ```powershell
  dotnet restore
  ```

- **Clean the project:**
  ```powershell
  dotnet clean
  ```

## Development Conventions

- **State Management:** Uses Scoped services (`ClienteService`) for logic and data access.
- **UI Components:** Uses standard Blazor components and Bootstrap for styling.
- **Error Handling:** Implements `try-catch` blocks in services and components for robust data operations.
- **Naming Conventions:** Follows standard C# / .NET conventions (PascalCase for classes, methods, and properties).
- **Namespaces:** Primary root namespace is `Blazor_ejercicio`.

## Project Structure

- `Components/`: Contains Razor components and layouts.
  - `Pages/`: Application pages (Routes).
  - `Layout/`: Main layout and navigation menu.
- `Models/`: Data transfer objects (DTOs).
- `Services/`: Business logic and data persistence services.
- `wwwroot/`: Static assets (CSS, JS, images).
- `Program.cs`: Application entry point and service registration.
