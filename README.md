# Employee Management System

A full-stack Employee Management System built with **React.js, ASP.NET Core Web API, Entity Framework Core, and Microsoft SQL Server**.

The application provides centralized employee and department management with JWT authentication and role-based access control for Admin and User accounts.

## Features

### Authentication & Authorization
- JWT-based authentication.
- ASP.NET Core Identity integration.
- Role-based access control (Admin and User).
- Temporary password support for newly created employee accounts.
- Mandatory password change functionality.
- Protected application routes.

### Employee Management
- Create employee accounts (Admin only).
- View employee records.
- Update employee details (Admin only).
- Delete employee records (Admin only).
- Search and filter employees.
- Salary range filtering.
- Department-based filtering.
- Sorting and pagination.

### Department Management
- Create departments (Admin only).
- View departments.
- Update departments (Admin only).
- Delete departments (Admin only).
- Duplicate department validation.

### User Features
- User profile.
- Change password.
- Role-based dashboard navigation.

## User Roles & Permissions

| Feature | Admin | User |
|---|---|---|
| View Employees | Yes | Yes |
| Add Employee | Yes | No |
| Edit Employee | Yes | No |
| Delete Employee | Yes | No |
| View Departments | Yes | Yes |
| Add Department | Yes | No |
| Edit Department | Yes | No |
| Delete Department | Yes | No |
| View Profile | Yes | Yes |
| Change Password | Yes | Yes |

## Technology Stack

| Layer | Technologies |
|---|---|
| Frontend | React.js, JavaScript, HTML, CSS |
| UI Framework | Bootstrap 5 |
| Backend | C#, ASP.NET Core Web API |
| ORM | Entity Framework Core |
| Database | Microsoft SQL Server |
| Authentication | ASP.NET Core Identity, JWT |
| API Documentation | Swagger / OpenAPI |
| Testing | xUnit, Moq |
| Version Control | Git, GitHub |
| Build Tool | Vite |

## Project Structure

```text
EMS-Employee_Management_System/
│
├── backend/
│   ├── EmployeeManagement.API/
│   │   ├── Controllers/
│   │   ├── Data/
│   │   ├── DTOs/
│   │   ├── Helpers/
│   │   ├── Middleware/
│   │   ├── Migrations/
│   │   ├── Models/
│   │   ├── Services/
│   │   ├── Program.cs
│   │   └── appsettings.json
│   │
│   └── EmployeeManagement.Tests/
│       ├── Auth/
│       ├── Departments/
│       └── Employees/
│
├── frontend/
│   ├── public/
│   ├── src/
│   │   ├── assets/
│   │   ├── components/
│   │   ├── context/
│   │   ├── layouts/
│   │   ├── pages/
│   │   └── services/
│   ├── package.json
│   └── vite.config.js
│
├── docs/
│   ├── architecture.md
│   └── screenshots/
│
└── README.md
```

## Application Architecture

The frontend communicates with the ASP.NET Core Web API using Axios. The API handles authentication, authorization, business logic, and database operations through Entity Framework Core.

See [Architecture Documentation](docs/architecture.md).

## Screenshots

### Authentication
![Login](docs/screenshots/login.png)

### Dashboard
![Admin Dashboard](docs/screenshots/admin-dashboard.png)

![User Dashboard](docs/screenshots/user-dashboard.png)

### Employee Management
![Employees](docs/screenshots/employees.png)

![Add Employee](docs/screenshots/add-employee.png)

### Department Management
![Departments](docs/screenshots/departments.png)

### User Profile
![Profile](docs/screenshots/profile.png)

### Change Password
![Change Password](docs/screenshots/change-password.png)

## API Endpoints

Base route: `/api`

### Authentication

| Method | Endpoint | Description | Access |
|---|---|---|---|
| POST | `/Auth/register` | Register user | Public |
| POST | `/Auth/login` | Login | Public |
| POST | `/Auth/change-password` | Change password | Authenticated |

### Employees

| Method | Endpoint | Description | Access |
|---|---|---|---|
| GET | `/Employees` | Get employees | Admin, User |
| GET | `/Employees/{id}` | Get employee by ID | Admin, User |
| POST | `/Employees` | Create employee account | Admin |
| PUT | `/Employees/{id}` | Update employee | Admin |
| DELETE | `/Employees/{id}` | Delete employee | Admin |

The employee listing endpoint supports search, department filtering, salary range filtering, sorting, and pagination.

### Departments

| Method | Endpoint | Description | Access |
|---|---|---|---|
| GET | `/Departments` | Get departments | Admin, User |
| GET | `/Departments/{id}` | Get department by ID | Admin, User |
| POST | `/Departments` | Create department | Admin |
| PUT | `/Departments/{id}` | Update department | Admin |
| DELETE | `/Departments/{id}` | Delete department | Admin |

## Prerequisites

Install the following tools before running the application:

- .NET SDK 11
- Node.js and npm
- Microsoft SQL Server
- Git
- Visual Studio Code or Visual Studio

## Installation & Setup

### 1. Clone the repository

```bash
git clone https://github.com/denish178/EMS-Employee_Management_System.git

cd EMS-Employee_Management_System
```

### 2. Configure the Backend

Navigate to the backend API project:

```bash
cd backend/EmployeeManagement.API
```

Configure the following settings using .NET User Secrets or environment variables:

- `ConnectionStrings:DefaultConnection`
- `Jwt:Key`
- `Jwt:Issuer`
- `Jwt:Audience`
- `Admin:Email`
- `Admin:Password`

Do not commit database credentials, JWT signing keys, or administrator passwords to GitHub.

### 3. Apply Database Migrations

```bash
dotnet restore

dotnet ef database update
```

Ensure that SQL Server is running and the database connection is configured correctly.

### 4. Run the Backend

```bash
dotnet run
```

The API will start using the configured ASP.NET Core launch settings.

In Development environment, Swagger UI is available at:

```text
/swagger
```

### 5. Configure the Frontend

Open another terminal:

```bash
cd frontend
```

Install dependencies:

```bash
npm install
```

Create a `.env` file in the frontend directory:

```env
VITE_API_BASE_URL=http://localhost:5002/api
```

Replace the URL with the actual API address if your backend uses a different port.

### 6. Run the Frontend

```bash
npm run dev
```

Open the local URL displayed by Vite in your terminal.

## Running Tests

Navigate to the backend directory:

```bash
cd backend
```

Run the backend test project:

```bash
dotnet test ./EmployeeManagement.Tests/EmployeeManagement.Tests.csproj
```

The test project uses xUnit and Moq.

## Deployment

The original project plan identifies:

- Frontend: Vercel
- Backend: Render

Deployment status and live application URLs will be added after deployment is verified.

## Future Improvements

- Automated frontend testing.
- API integration testing.
- CI/CD pipeline.
- Enhanced reporting and analytics.
- Additional security and audit capabilities.

## Author

**Denish Murawala**

- GitHub: [denish178](https://github.com/denish178)
- Repository: [Employee Management System](https://github.com/denish178/EMS-Employee_Management_System)
