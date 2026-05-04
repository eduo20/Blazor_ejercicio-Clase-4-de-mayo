# Blazor Ejercicio - Project Overview

This is a Blazor Web App (Interactive Server Mode) built with .NET 10.0. The application manages a list of clients, storing data in a local JSON file.

## Architecture & Technology Stack

- **Framework:** .NET 10.0 (ASP.NET Core / Blazor)
- **Render Mode:** Interactive Server
- **Data Persistence:** JSON file-based storage (`clientes.json`)
- **Key Components:**
  - `Models/Cliente.cs`: Data model for clients (Nit, Nombre, Apellido).
  - `Services/ClienteService.cs`: Service for reading and writing client data to `clientes.json`.
  - `Components/Pages/ClientesIngresar.razor`: Page for registering new clients with validation.
  - `Components/Pages/ClientesListar.razor`: Page for displaying the list of registered clients.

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
