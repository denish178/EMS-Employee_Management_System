
# Employee Management System – API Documentation

## 1. Overview

The Employee Management System API is built using ASP.NET Core Web API.

It provides endpoints for authentication, employee management, and department management.

### Base URL

```text
http://localhost:5002/api
```

Replace the URL with the actual backend address configured in your environment.

### Authentication

The API uses JWT Bearer Authentication.

For protected endpoints, include the JWT token in the request header:

```http
Authorization: Bearer YOUR_JWT_TOKEN
```

### User Roles

The application supports two roles:

- Admin
- User

Admin users can manage employee and department records. Both Admin and User roles can view employee and department information.

---

## 2. Authentication APIs

Base route: `/api/Auth`

### 2.1 Register User

**Endpoint**

```http
POST /api/Auth/register
```

**Access:** Public

**Description:** Registers a new user account.

**Request Body:** `RegisterDto`

**Success Response:** `200 OK`

**Error Responses:**

| Status Code | Description |
|---|---|
| 400 Bad Request | Registration validation or user creation failure |

### 2.2 Login

**Endpoint**

```http
POST /api/Auth/login
```

**Access:** Public

**Description:** Authenticates a user and returns an authentication response containing a JWT token.

**Request Body:** `LoginDto`

**Success Response:** `200 OK`

**Error Responses:**

| Status Code | Description |
|---|---|
| 401 Unauthorized | Invalid email or password |

### 2.3 Change Password

**Endpoint**

```http
POST /api/Auth/change-password
```

**Access:** Authenticated users

**Description:** Changes the password of the currently authenticated user.

The user ID is extracted from the JWT claims.

**Request Body:** `ChangePasswordDto`

**Success Response:** `200 OK`

**Error Responses:**

| Status Code | Description |
|---|---|
| 400 Bad Request | Password change operation failed |
| 401 Unauthorized | Invalid user or current password |

---

## 3. Employee APIs

Base route: `/api/Employees`

### 3.1 Get All Employees

**Endpoint**

```http
GET /api/Employees
```

**Access:** Admin, User

**Description:** Retrieves employees with filtering, searching, sorting, and pagination.

**Query Parameters**

| Parameter | Type | Description |
|---|---|---|
| search | string | Search employees |
| departmentId | int | Filter by department |
| minSalary | decimal | Minimum salary |
| maxSalary | decimal | Maximum salary |
| sortBy | string | Field used for sorting |
| sortOrder | string | Sorting direction |
| page | int | Page number (default: 1) |
| pageSize | int | Records per page (default: 10, maximum: 100) |

**Example Request**

```http
GET /api/Employees?search=Rahul&departmentId=2&page=1&pageSize=10
```

**Success Response:** `200 OK`

**Error Responses:**

| Status Code | Description |
|---|---|
| 400 Bad Request | Invalid pagination parameters |

### 3.2 Get Employee By ID

**Endpoint**

```http
GET /api/Employees/{id}
```

**Access:** Admin, User

**Description:** Retrieves an employee using their ID.

**Success Response:** `200 OK`

**Error Responses:**

| Status Code | Description |
|---|---|
| 404 Not Found | Employee does not exist |

### 3.3 Create Employee

**Endpoint**

```http
POST /api/Employees
```

**Access:** Admin

**Description:** Creates an employee record and associated login account.

**Request Body:** `CreateEmployeeDto`

**Success Response:** `201 Created`

**Error Responses:**

| Status Code | Description |
|---|---|
| 400 Bad Request | Invalid employee information or account creation failure |
| 409 Conflict | Duplicate information |

### 3.4 Update Employee

**Endpoint**

```http
PUT /api/Employees/{id}
```

**Access:** Admin

**Description:** Updates an existing employee record.

**Request Body:** `UpdateEmployeeDto`

**Success Response:** `200 OK`

**Error Responses:**

| Status Code | Description |
|---|---|
| 400 Bad Request | Invalid employee information |
| 404 Not Found | Employee does not exist |
| 409 Conflict | Duplicate information |

### 3.5 Delete Employee

**Endpoint**

```http
DELETE /api/Employees/{id}
```

**Access:** Admin

**Description:** Deletes an employee record.

**Success Response:** `204 No Content`

**Error Responses:**

| Status Code | Description |
|---|---|
| 404 Not Found | Employee does not exist |

---

## 4. Department APIs

Base route: `/api/Departments`

### 4.1 Get All Departments

**Endpoint**

```http
GET /api/Departments
```

**Access:** Admin, User

**Description:** Retrieves all departments.

**Success Response:** `200 OK`

### 4.2 Get Department By ID

**Endpoint**

```http
GET /api/Departments/{id}
```

**Access:** Admin, User

**Description:** Retrieves a department using its ID.

**Success Response:** `200 OK`

**Error Responses:**

| Status Code | Description |
|---|---|
| 404 Not Found | Department does not exist |

### 4.3 Create Department

**Endpoint**

```http
POST /api/Departments
```

**Access:** Admin

**Description:** Creates a new department.

**Request Body:** `CreateDepartmentDto`

**Success Response:** `201 Created`

**Error Responses:**

| Status Code | Description |
|---|---|
| 400 Bad Request | Invalid department information |
| 409 Conflict | Department already exists |

### 4.4 Update Department

**Endpoint**

```http
PUT /api/Departments/{id}
```

**Access:** Admin

**Description:** Updates an existing department.

**Request Body:** `UpdateDepartmentDto`

**Success Response:** `200 OK`

**Error Responses:**

| Status Code | Description |
|---|---|
| 400 Bad Request | Invalid department information |
| 404 Not Found | Department does not exist |
| 409 Conflict | Department already exists |

### 4.5 Delete Department

**Endpoint**

```http
DELETE /api/Departments/{id}
```

**Access:** Admin

**Description:** Deletes a department.

**Success Response:** `204 No Content`

**Error Responses:**

| Status Code | Description |
|---|---|
| 404 Not Found | Department does not exist |

---

## 5. HTTP Status Codes

| Status Code | Meaning |
|---|---|
| 200 | OK – Request successful |
| 201 | Created – Resource created successfully |
| 204 | No Content – Request successful without response body |
| 400 | Bad Request – Invalid request |
| 401 | Unauthorized – Authentication required or invalid credentials |
| 404 | Not Found – Requested resource not found |
| 409 | Conflict – Duplicate resource or conflicting information |

---

## 6. API Testing

The API can be explored and tested using Swagger UI.

During Development, open:

```text
/swagger
```

For protected endpoints:

1. Login using valid credentials.
2. Copy the JWT token from the authentication response.
3. Click the Authorize option in Swagger.
4. Enter the Bearer token.
5. Execute the required API requests.

---

## 7. Related Documentation

- [Project README](../README.md)
- [System Architecture](architecture.md)
