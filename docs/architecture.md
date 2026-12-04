
# System Architecture

## Employee Management System

The Employee Management System follows a layered architecture. The React frontend communicates with the ASP.NET Core Web API through HTTP requests. The backend processes requests through controllers and services, while Entity Framework Core handles database operations.

## Architecture Diagram

```mermaid
flowchart TD
    A[Admin / User] --> B[React Frontend]
    B --> C[Axios API Client]
    C -->|HTTP Requests + JWT| D[ASP.NET Core Web API]

    D --> E[Authentication & Authorization]
    E --> F[API Controllers]

    F --> G[Auth Service]
    F --> H[Employee Service]
    F --> I[Department Service]
    F --> J[Employee Account Service]

    G --> K[Entity Framework Core]
    H --> K
    I --> K
    J --> K

    K --> L[(Microsoft SQL Server)]

    D --> M[Global Exception Middleware]
    D --> N[Password Change Middleware]
</mermaid>
```

## Main Components

### 1. Frontend
- React.js
- React Router
- Axios
- Bootstrap 5
- Context API

### 2. Backend
- ASP.NET Core Web API
- Controllers
- Service Layer
- DTOs
- Middleware

### 3. Authentication
- ASP.NET Core Identity
- JWT Bearer Authentication
- Role-based Authorization

### 4. Database
- Microsoft SQL Server
- Entity Framework Core
- Code-First Migrations
