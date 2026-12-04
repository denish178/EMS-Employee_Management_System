using EmployeeManagement.API.Data;
using EmployeeManagement.API.Services.Implementations;
using Microsoft.EntityFrameworkCore;
using EmployeeManagement.API.DTOs.Employees;
using EmployeeManagement.API.Models;
using System.Linq;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace EmployeeManagement.Tests.Employees;

public class EmployeeServiceTests
{
    private readonly ApplicationDbContext _context;
    private readonly EmployeeService _employeeService;
    private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;

    public EmployeeServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
    .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
    .ConfigureWarnings(warnings =>
        warnings.Ignore(
            Microsoft.EntityFrameworkCore.Diagnostics
                .InMemoryEventId.TransactionIgnoredWarning))
    .Options;

        _context = new ApplicationDbContext(options);

        var store = new Mock<IUserStore<ApplicationUser>>();

_userManagerMock = new Mock<UserManager<ApplicationUser>>(
    store.Object,
    null!, null!, null!, null!, null!, null!, null!, null!);

_employeeService = new EmployeeService(
    _context,
    _userManagerMock.Object);
    }

    [Fact]
public async Task GetEmployeeByIdAsync_ExistingEmployee_ReturnsEmployee()
{
    // Arrange
    var employee = new Employee
    {
        FirstName = "Rahul",
        LastName = "Sharma",
        Email = "rahul@example.com",
        Phone = "9876543210",
        Salary = 45000,
        HireDate = new DateTime(2026, 1, 1),
        DepartmentId = 1
    };

    _context.Employees.Add(employee);
    await _context.SaveChangesAsync();

    // Act
    var result = await _employeeService.GetEmployeeByIdAsync(employee.Id);

    // Assert
    Assert.NotNull(result);
    Assert.Equal("Rahul", result.FirstName);
    Assert.Equal("Sharma", result.LastName);
    Assert.Equal("rahul@example.com", result.Email);
}

[Fact]
public async Task GetEmployeeByIdAsync_NonExistingEmployee_ReturnsNull()
{
    // Arrange
    int employeeId = 999;

    // Act
    var result = await _employeeService.GetEmployeeByIdAsync(employeeId);

    // Assert
    Assert.Null(result);
}

[Fact]
public async Task CreateEmployeeAsync_ValidEmployee_ReturnsCreatedEmployee()
{
    // Arrange
    var department = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    _context.Departments.Add(department);
    await _context.SaveChangesAsync();

    var dto = new CreateEmployeeDto
    {
        FirstName = "Amit",
        LastName = "Patel",
        Email = "amit@example.com",
        Phone = "9876543210",
        Salary = 50000,
        HireDate = new DateTime(2026, 1, 1),
        DepartmentId = department.Id
    };

    // Act
    var result = await _employeeService.CreateEmployeeAsync(dto);

    // Assert
    Assert.NotNull(result);
    Assert.True(result.Id > 0);
    Assert.Equal("Amit", result.FirstName);
    Assert.Equal("Patel", result.LastName);
    Assert.Equal("amit@example.com", result.Email);
    Assert.Equal(department.Id, result.DepartmentId);
}

[Fact]
public async Task CreateEmployeeAsync_InvalidDepartment_ThrowsException()
{
    // Arrange
    var dto = new CreateEmployeeDto
    {
        FirstName = "Amit",
        LastName = "Patel",
        Email = "amit@example.com",
        Phone = "9876543210",
        Salary = 50000,
        HireDate = new DateTime(2026, 1, 1),
        DepartmentId = 999
    };

    // Act & Assert
    await Assert.ThrowsAsync<InvalidOperationException>(
        () => _employeeService.CreateEmployeeAsync(dto)
    );
}

[Fact]
public async Task CreateEmployeeAsync_DuplicateEmail_ThrowsException()
{
    // Arrange
    var department = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    _context.Departments.Add(department);
    await _context.SaveChangesAsync();

    var existingEmployee = new Employee
    {
        FirstName = "Rahul",
        LastName = "Sharma",
        Email = "rahul@example.com",
        Phone = "9876543210",
        Salary = 45000,
        HireDate = new DateTime(2026, 1, 1),
        DepartmentId = department.Id
    };

    _context.Employees.Add(existingEmployee);
    await _context.SaveChangesAsync();

    var newEmployeeDto = new CreateEmployeeDto
    {
        FirstName = "Amit",
        LastName = "Patel",
        Email = "rahul@example.com", // Duplicate email
        Phone = "9876543211",
        Salary = 50000,
        HireDate = new DateTime(2026, 2, 1),
        DepartmentId = department.Id
    };

    // Act & Assert
    await Assert.ThrowsAsync<InvalidOperationException>(
        () => _employeeService.CreateEmployeeAsync(newEmployeeDto)
    );
}

[Fact]
public async Task UpdateEmployeeAsync_ExistingEmployee_ReturnsUpdatedEmployee()
{
    // Arrange
    var department = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    _context.Departments.Add(department);
    await _context.SaveChangesAsync();

    var employee = new Employee
    {
        FirstName = "Rahul",
        LastName = "Sharma",
        Email = "rahul@example.com",
        Phone = "9876543210",
        Salary = 45000,
        HireDate = new DateTime(2026, 1, 1),
        DepartmentId = department.Id
    };

    _context.Employees.Add(employee);
    await _context.SaveChangesAsync();

    var updateDto = new UpdateEmployeeDto
    {
        FirstName = "Rahul",
        LastName = "Sharma",
        Email = "rahul.updated@example.com",
        Phone = "9999999999",
        Salary = 60000,
        HireDate = new DateTime(2026, 1, 1),
        DepartmentId = department.Id
    };

    // Act
    var result = await _employeeService.UpdateEmployeeAsync(employee.Id, updateDto);

    // Assert
    Assert.NotNull(result);
    Assert.Equal("rahul.updated@example.com", result.Email);
    Assert.Equal("9999999999", result.Phone);
    Assert.Equal(60000, result.Salary);
}

[Fact]
public async Task UpdateEmployeeAsync_NonExistingEmployee_ReturnsNull()
{
    // Arrange
    int employeeId = 999;

    var department = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    _context.Departments.Add(department);
    await _context.SaveChangesAsync();

    var updateDto = new UpdateEmployeeDto
    {
        FirstName = "Amit",
        LastName = "Patel",
        Email = "amit@example.com",
        Phone = "9876543210",
        Salary = 50000,
        HireDate = new DateTime(2026, 1, 1),
        DepartmentId = department.Id
    };

    // Act
    var result = await _employeeService.UpdateEmployeeAsync(employeeId, updateDto);

    // Assert
    Assert.Null(result);
}

[Fact]
public async Task DeleteEmployeeAsync_ExistingEmployee_ReturnsTrue()
{
    // Arrange
    var employee = new Employee
    {
        FirstName = "Rahul",
        LastName = "Sharma",
        Email = "rahul@example.com",
        Phone = "9876543210",
        Salary = 45000,
        HireDate = new DateTime(2026, 1, 1),
        DepartmentId = 1
    };

    _context.Employees.Add(employee);
    await _context.SaveChangesAsync();

    // Act
    var result = await _employeeService.DeleteEmployeeAsync(employee.Id);

    // Assert
    Assert.True(result);

    var deletedEmployee = await _context.Employees.FindAsync(employee.Id);
    Assert.Null(deletedEmployee);
}

[Fact]
public async Task DeleteEmployeeAsync_NonExistingEmployee_ReturnsFalse()
{
    // Arrange
    int employeeId = 999;

    // Act
    var result = await _employeeService.DeleteEmployeeAsync(employeeId);

    // Assert
    Assert.False(result);
}

[Fact]
public async Task GetEmployeesAsync_SearchByName_ReturnsMatchingEmployees()
{
    // Arrange
    var department = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    _context.Departments.Add(department);
    await _context.SaveChangesAsync();

    _context.Employees.AddRange(
        new Employee
        {
            FirstName = "Rahul",
            LastName = "Sharma",
            Email = "rahul@example.com",
            Salary = 45000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Amit",
            LastName = "Patel",
            Email = "amit@example.com",
            Salary = 50000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        }
    );

    await _context.SaveChangesAsync();

    // Act
    var result = await _employeeService.GetEmployeesAsync(
        search: "Rahul",
        departmentId: null,
        minSalary: null,
        maxSalary: null,
        sortBy: null,
        sortOrder: null,
        page: 1,
        pageSize: 10
    );

    // Assert
    Assert.Equal(1, result.TotalRecords);
    Assert.Single(result.Employees);
    Assert.Equal("Rahul", result.Employees.First().FirstName);
}


[Fact]
public async Task GetEmployeesAsync_SearchByEmail_ReturnsMatchingEmployee()
{
    // Arrange
    var department = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    _context.Departments.Add(department);
    await _context.SaveChangesAsync();

    _context.Employees.AddRange(
        new Employee
        {
            FirstName = "Rahul",
            LastName = "Sharma",
            Email = "rahul@example.com",
            Salary = 45000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Amit",
            LastName = "Patel",
            Email = "amit@example.com",
            Salary = 50000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        }
    );

    await _context.SaveChangesAsync();

    // Act
    var result = await _employeeService.GetEmployeesAsync(
        search: "amit@example.com",
        departmentId: null,
        minSalary: null,
        maxSalary: null,
        sortBy: null,
        sortOrder: null,
        page: 1,
        pageSize: 10
    );

    // Assert
    Assert.Equal(1, result.TotalRecords);
    Assert.Single(result.Employees);
    Assert.Equal("amit@example.com", result.Employees.First().Email);
}

[Fact]
public async Task GetEmployeesAsync_DepartmentFilter_ReturnsOnlyMatchingEmployees()
{
    // Arrange
    var itDepartment = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    var hrDepartment = new Department
    {
        Name = "HR",
        Description = "Human Resources"
    };

    _context.Departments.AddRange(itDepartment, hrDepartment);
    await _context.SaveChangesAsync();

    _context.Employees.AddRange(
        new Employee
        {
            FirstName = "Rahul",
            LastName = "Sharma",
            Email = "rahul@example.com",
            Salary = 45000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = itDepartment.Id
        },
        new Employee
        {
            FirstName = "Amit",
            LastName = "Patel",
            Email = "amit@example.com",
            Salary = 50000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = hrDepartment.Id
        }
    );

    await _context.SaveChangesAsync();

    // Act
    var result = await _employeeService.GetEmployeesAsync(
        search: null,
        departmentId: itDepartment.Id,
        minSalary: null,
        maxSalary: null,
        sortBy: null,
        sortOrder: null,
        page: 1,
        pageSize: 10
    );

    // Assert
    Assert.Equal(1, result.TotalRecords);
    Assert.Single(result.Employees);
    Assert.Equal(itDepartment.Id, result.Employees.First().DepartmentId);
}

[Fact]
public async Task GetEmployeesAsync_MinSalaryFilter_ReturnsMatchingEmployees()
{
    // Arrange
    var department = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    _context.Departments.Add(department);
    await _context.SaveChangesAsync();

    _context.Employees.AddRange(
        new Employee
        {
            FirstName = "Rahul",
            LastName = "Sharma",
            Email = "rahul@example.com",
            Salary = 45000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Amit",
            LastName = "Patel",
            Email = "amit@example.com",
            Salary = 60000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Neha",
            LastName = "Shah",
            Email = "neha@example.com",
            Salary = 75000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        }
    );

    await _context.SaveChangesAsync();

    // Act
    var result = await _employeeService.GetEmployeesAsync(
        search: null,
        departmentId: null,
        minSalary: 50000,
        maxSalary: null,
        sortBy: null,
        sortOrder: null,
        page: 1,
        pageSize: 10
    );

    // Assert
    Assert.Equal(2, result.TotalRecords);
    Assert.Equal(2, result.Employees.Count());
    Assert.All(result.Employees, employee => Assert.True(employee.Salary >= 50000));
}

[Fact]
public async Task GetEmployeesAsync_MaxSalaryFilter_ReturnsMatchingEmployees()
{
    // Arrange
    var department = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    _context.Departments.Add(department);
    await _context.SaveChangesAsync();

    _context.Employees.AddRange(
        new Employee
        {
            FirstName = "Rahul",
            LastName = "Sharma",
            Email = "rahul@example.com",
            Salary = 45000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Amit",
            LastName = "Patel",
            Email = "amit@example.com",
            Salary = 50000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Neha",
            LastName = "Shah",
            Email = "neha@example.com",
            Salary = 75000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        }
    );

    await _context.SaveChangesAsync();

    // Act
    var result = await _employeeService.GetEmployeesAsync(
        search: null,
        departmentId: null,
        minSalary: null,
        maxSalary: 50000,
        sortBy: null,
        sortOrder: null,
        page: 1,
        pageSize: 10
    );

    // Assert
    Assert.Equal(2, result.TotalRecords);
    Assert.Equal(2, result.Employees.Count());
    Assert.All(result.Employees, employee => Assert.True(employee.Salary <= 50000));
}

[Fact]
public async Task GetEmployeesAsync_SalaryRangeFilter_ReturnsMatchingEmployees()
{
    // Arrange
    var department = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    _context.Departments.Add(department);
    await _context.SaveChangesAsync();

    _context.Employees.AddRange(
        new Employee
        {
            FirstName = "Rahul",
            LastName = "Sharma",
            Email = "rahul@example.com",
            Salary = 45000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Amit",
            LastName = "Patel",
            Email = "amit@example.com",
            Salary = 60000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Neha",
            LastName = "Shah",
            Email = "neha@example.com",
            Salary = 75000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        }
    );

    await _context.SaveChangesAsync();

    // Act
    var result = await _employeeService.GetEmployeesAsync(
        search: null,
        departmentId: null,
        minSalary: 50000,
        maxSalary: 70000,
        sortBy: null,
        sortOrder: null,
        page: 1,
        pageSize: 10
    );

    // Assert
    Assert.Equal(1, result.TotalRecords);
    Assert.Single(result.Employees);

    var employee = result.Employees.First();

    Assert.Equal("Amit", employee.FirstName);
    Assert.True(employee.Salary >= 50000);
    Assert.True(employee.Salary <= 70000);
}

[Fact]
public async Task GetEmployeesAsync_Pagination_ReturnsCorrectPage()
{
    // Arrange
    var department = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    _context.Departments.Add(department);
    await _context.SaveChangesAsync();

    for (int i = 1; i <= 5; i++)
    {
        _context.Employees.Add(new Employee
        {
            FirstName = $"Employee{i}",
            LastName = "Test",
            Email = $"employee{i}@example.com",
            Salary = 40000 + (i * 1000),
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        });
    }

    await _context.SaveChangesAsync();

    // Act
    var result = await _employeeService.GetEmployeesAsync(
        search: null,
        departmentId: null,
        minSalary: null,
        maxSalary: null,
        sortBy: null,
        sortOrder: null,
        page: 2,
        pageSize: 2
    );

    // Assert
    Assert.Equal(5, result.TotalRecords);
    Assert.Equal(2, result.Page);
    Assert.Equal(2, result.PageSize);
    Assert.Equal(3, result.TotalPages);
    Assert.Equal(2, result.Employees.Count());
}

[Fact]
public async Task GetEmployeesAsync_SortBySalaryDescending_ReturnsSortedEmployees()
{
    // Arrange
    var department = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    _context.Departments.Add(department);
    await _context.SaveChangesAsync();

    _context.Employees.AddRange(
        new Employee
        {
            FirstName = "Rahul",
            LastName = "Sharma",
            Email = "rahul@example.com",
            Salary = 40000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Amit",
            LastName = "Patel",
            Email = "amit@example.com",
            Salary = 60000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Neha",
            LastName = "Shah",
            Email = "neha@example.com",
            Salary = 80000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        }
    );

    await _context.SaveChangesAsync();

    // Act
    var result = await _employeeService.GetEmployeesAsync(
        search: null,
        departmentId: null,
        minSalary: null,
        maxSalary: null,
        sortBy: "salary",
        sortOrder: "desc",
        page: 1,
        pageSize: 10
    );

    // Assert
    var employees = result.Employees.ToList();

    Assert.Equal(3, employees.Count);
    Assert.Equal(80000, employees[0].Salary);
    Assert.Equal(60000, employees[1].Salary);
    Assert.Equal(40000, employees[2].Salary);
}

[Fact]
public async Task GetEmployeesAsync_SortBySalaryAscending_ReturnsSortedEmployees()
{
    // Arrange
    var department = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    _context.Departments.Add(department);
    await _context.SaveChangesAsync();

    _context.Employees.AddRange(
        new Employee
        {
            FirstName = "Rahul",
            LastName = "Sharma",
            Email = "rahul@example.com",
            Salary = 40000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Amit",
            LastName = "Patel",
            Email = "amit@example.com",
            Salary = 60000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Neha",
            LastName = "Shah",
            Email = "neha@example.com",
            Salary = 80000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        }
    );

    await _context.SaveChangesAsync();

    // Act
    var result = await _employeeService.GetEmployeesAsync(
        search: null,
        departmentId: null,
        minSalary: null,
        maxSalary: null,
        sortBy: "salary",
        sortOrder: "asc",
        page: 1,
        pageSize: 10
    );

    // Assert
    var employees = result.Employees.ToList();

    Assert.Equal(3, employees.Count);
    Assert.Equal(40000, employees[0].Salary);
    Assert.Equal(60000, employees[1].Salary);
    Assert.Equal(80000, employees[2].Salary);
}

[Fact]
public async Task GetEmployeesAsync_SortByFirstNameAscending_ReturnsSortedEmployees()
{
    // Arrange
    var department = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    _context.Departments.Add(department);
    await _context.SaveChangesAsync();

    _context.Employees.AddRange(
        new Employee
        {
            FirstName = "Rahul",
            LastName = "Sharma",
            Email = "rahul@example.com",
            Salary = 40000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Amit",
            LastName = "Patel",
            Email = "amit@example.com",
            Salary = 60000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Neha",
            LastName = "Shah",
            Email = "neha@example.com",
            Salary = 80000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        }
    );

    await _context.SaveChangesAsync();

    // Act
    var result = await _employeeService.GetEmployeesAsync(
        search: null,
        departmentId: null,
        minSalary: null,
        maxSalary: null,
        sortBy: "firstName",
        sortOrder: "asc",
        page: 1,
        pageSize: 10
    );

    // Assert
    var employees = result.Employees.ToList();

    Assert.Equal(3, employees.Count);
    Assert.Equal("Amit", employees[0].FirstName);
    Assert.Equal("Neha", employees[1].FirstName);
    Assert.Equal("Rahul", employees[2].FirstName);
}

[Fact]
public async Task GetEmployeesAsync_SortByFirstNameDescending_ReturnsSortedEmployees()
{
    // Arrange
    var department = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    _context.Departments.Add(department);
    await _context.SaveChangesAsync();

    _context.Employees.AddRange(
        new Employee
        {
            FirstName = "Rahul",
            LastName = "Sharma",
            Email = "rahul@example.com",
            Salary = 40000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Amit",
            LastName = "Patel",
            Email = "amit@example.com",
            Salary = 60000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Neha",
            LastName = "Shah",
            Email = "neha@example.com",
            Salary = 80000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        }
    );

    await _context.SaveChangesAsync();

    // Act
    var result = await _employeeService.GetEmployeesAsync(
        search: null,
        departmentId: null,
        minSalary: null,
        maxSalary: null,
        sortBy: "firstName",
        sortOrder: "desc",
        page: 1,
        pageSize: 10
    );

    // Assert
    var employees = result.Employees.ToList();

    Assert.Equal(3, employees.Count);
    Assert.Equal("Rahul", employees[0].FirstName);
    Assert.Equal("Neha", employees[1].FirstName);
    Assert.Equal("Amit", employees[2].FirstName);
}

[Fact]
public async Task GetEmployeesAsync_SortByLastNameAscending_ReturnsSortedEmployees()
{
    // Arrange
    var department = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    _context.Departments.Add(department);
    await _context.SaveChangesAsync();

    _context.Employees.AddRange(
        new Employee
        {
            FirstName = "Rahul",
            LastName = "Sharma",
            Email = "rahul@example.com",
            Salary = 40000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Amit",
            LastName = "Patel",
            Email = "amit@example.com",
            Salary = 60000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Neha",
            LastName = "Shah",
            Email = "neha@example.com",
            Salary = 80000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        }
    );

    await _context.SaveChangesAsync();

    // Act
    var result = await _employeeService.GetEmployeesAsync(
        search: null,
        departmentId: null,
        minSalary: null,
        maxSalary: null,
        sortBy: "lastName",
        sortOrder: "asc",
        page: 1,
        pageSize: 10
    );

    // Assert
    var employees = result.Employees.ToList();

    Assert.Equal(3, employees.Count);
    Assert.Equal("Patel", employees[0].LastName);
    Assert.Equal("Shah", employees[1].LastName);
    Assert.Equal("Sharma", employees[2].LastName);
}

[Fact]
public async Task GetEmployeesAsync_SortByLastNameDescending_ReturnsSortedEmployees()
{
    // Arrange
    var department = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    _context.Departments.Add(department);
    await _context.SaveChangesAsync();

    _context.Employees.AddRange(
        new Employee
        {
            FirstName = "Rahul",
            LastName = "Sharma",
            Email = "rahul@example.com",
            Salary = 40000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Amit",
            LastName = "Patel",
            Email = "amit@example.com",
            Salary = 60000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Neha",
            LastName = "Shah",
            Email = "neha@example.com",
            Salary = 80000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        }
    );

    await _context.SaveChangesAsync();

    // Act
    var result = await _employeeService.GetEmployeesAsync(
        search: null,
        departmentId: null,
        minSalary: null,
        maxSalary: null,
        sortBy: "lastName",
        sortOrder: "desc",
        page: 1,
        pageSize: 10
    );

    // Assert
    var employees = result.Employees.ToList();

    Assert.Equal(3, employees.Count);
    Assert.Equal("Sharma", employees[0].LastName);
    Assert.Equal("Shah", employees[1].LastName);
    Assert.Equal("Patel", employees[2].LastName);
}

[Fact]
public async Task GetEmployeesAsync_SortByHireDateAscending_ReturnsSortedEmployees()
{
    // Arrange
    var department = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    _context.Departments.Add(department);
    await _context.SaveChangesAsync();

    _context.Employees.AddRange(
        new Employee
        {
            FirstName = "Rahul",
            LastName = "Sharma",
            Email = "rahul@example.com",
            Salary = 40000,
            HireDate = new DateTime(2026, 3, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Amit",
            LastName = "Patel",
            Email = "amit@example.com",
            Salary = 60000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Neha",
            LastName = "Shah",
            Email = "neha@example.com",
            Salary = 80000,
            HireDate = new DateTime(2026, 2, 1),
            DepartmentId = department.Id
        }
    );

    await _context.SaveChangesAsync();

    // Act
    var result = await _employeeService.GetEmployeesAsync(
        search: null,
        departmentId: null,
        minSalary: null,
        maxSalary: null,
        sortBy: "hireDate",
        sortOrder: "asc",
        page: 1,
        pageSize: 10
    );

    // Assert
    var employees = result.Employees.ToList();

    Assert.Equal(3, employees.Count);
    Assert.Equal("Amit", employees[0].FirstName);   // Jan
    Assert.Equal("Neha", employees[1].FirstName);   // Feb
    Assert.Equal("Rahul", employees[2].FirstName);  // Mar
}

[Fact]
public async Task GetEmployeesAsync_SortByHireDateDescending_ReturnsSortedEmployees()
{
    // Arrange
    var department = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    _context.Departments.Add(department);
    await _context.SaveChangesAsync();

    _context.Employees.AddRange(
        new Employee
        {
            FirstName = "Rahul",
            LastName = "Sharma",
            Email = "rahul@example.com",
            Salary = 40000,
            HireDate = new DateTime(2026, 3, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Amit",
            LastName = "Patel",
            Email = "amit@example.com",
            Salary = 60000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = department.Id
        },
        new Employee
        {
            FirstName = "Neha",
            LastName = "Shah",
            Email = "neha@example.com",
            Salary = 80000,
            HireDate = new DateTime(2026, 2, 1),
            DepartmentId = department.Id
        }
    );

    await _context.SaveChangesAsync();

    // Act
    var result = await _employeeService.GetEmployeesAsync(
        search: null,
        departmentId: null,
        minSalary: null,
        maxSalary: null,
        sortBy: "hireDate",
        sortOrder: "desc",
        page: 1,
        pageSize: 10
    );

    // Assert
    var employees = result.Employees.ToList();

    Assert.Equal(3, employees.Count);
    Assert.Equal("Rahul", employees[0].FirstName); // March
    Assert.Equal("Neha", employees[1].FirstName);  // February
    Assert.Equal("Amit", employees[2].FirstName);  // January
}

[Fact]
public async Task GetEmployeesAsync_SortByDepartmentAscending_ReturnsSortedEmployees()
{
    // Arrange
    var hrDepartment = new Department
    {
        Name = "HR",
        Description = "Human Resources"
    };

    var itDepartment = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    var financeDepartment = new Department
    {
        Name = "Finance",
        Description = "Finance Department"
    };

    _context.Departments.AddRange(
        hrDepartment,
        itDepartment,
        financeDepartment
    );

    await _context.SaveChangesAsync();

    _context.Employees.AddRange(
        new Employee
        {
            FirstName = "Rahul",
            LastName = "Sharma",
            Email = "rahul@example.com",
            Salary = 40000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = itDepartment.Id
        },
        new Employee
        {
            FirstName = "Amit",
            LastName = "Patel",
            Email = "amit@example.com",
            Salary = 60000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = hrDepartment.Id
        },
        new Employee
        {
            FirstName = "Neha",
            LastName = "Shah",
            Email = "neha@example.com",
            Salary = 80000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = financeDepartment.Id
        }
    );

    await _context.SaveChangesAsync();

    // Act
    var result = await _employeeService.GetEmployeesAsync(
        search: null,
        departmentId: null,
        minSalary: null,
        maxSalary: null,
        sortBy: "department",
        sortOrder: "asc",
        page: 1,
        pageSize: 10
    );

    // Assert
    var employees = result.Employees.ToList();

    Assert.Equal(3, employees.Count);
    Assert.Equal("Finance", employees[0].DepartmentName);
    Assert.Equal("HR", employees[1].DepartmentName);
    Assert.Equal("IT", employees[2].DepartmentName);
}

[Fact]
public async Task GetEmployeesAsync_SortByDepartmentDescending_ReturnsSortedEmployees()
{
    // Arrange
    var hrDepartment = new Department
    {
        Name = "HR",
        Description = "Human Resources"
    };

    var itDepartment = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    var financeDepartment = new Department
    {
        Name = "Finance",
        Description = "Finance Department"
    };

    _context.Departments.AddRange(
        hrDepartment,
        itDepartment,
        financeDepartment
    );

    await _context.SaveChangesAsync();

    _context.Employees.AddRange(
        new Employee
        {
            FirstName = "Rahul",
            LastName = "Sharma",
            Email = "rahul@example.com",
            Salary = 40000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = itDepartment.Id
        },
        new Employee
        {
            FirstName = "Amit",
            LastName = "Patel",
            Email = "amit@example.com",
            Salary = 60000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = hrDepartment.Id
        },
        new Employee
        {
            FirstName = "Neha",
            LastName = "Shah",
            Email = "neha@example.com",
            Salary = 80000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = financeDepartment.Id
        }
    );

    await _context.SaveChangesAsync();

    // Act
    var result = await _employeeService.GetEmployeesAsync(
        search: null,
        departmentId: null,
        minSalary: null,
        maxSalary: null,
        sortBy: "department",
        sortOrder: "desc",
        page: 1,
        pageSize: 10
    );

    // Assert
    var employees = result.Employees.ToList();

    Assert.Equal(3, employees.Count);
    Assert.Equal("IT", employees[0].DepartmentName);
    Assert.Equal("HR", employees[1].DepartmentName);
    Assert.Equal("Finance", employees[2].DepartmentName);
}

[Fact]
public async Task GetEmployeesAsync_CombinedFilters_ReturnsMatchingEmployees()
{
    // Arrange
    var itDepartment = new Department
    {
        Name = "IT",
        Description = "Information Technology"
    };

    var hrDepartment = new Department
    {
        Name = "HR",
        Description = "Human Resources"
    };

    _context.Departments.AddRange(itDepartment, hrDepartment);
    await _context.SaveChangesAsync();

    _context.Employees.AddRange(
        new Employee
        {
            FirstName = "Rahul",
            LastName = "Sharma",
            Email = "rahul@example.com",
            Salary = 60000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = itDepartment.Id
        },
        new Employee
        {
            FirstName = "Rahul",
            LastName = "Patel",
            Email = "rahul.patel@example.com",
            Salary = 65000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = hrDepartment.Id
        },
        new Employee
        {
            FirstName = "Amit",
            LastName = "Shah",
            Email = "amit@example.com",
            Salary = 65000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = itDepartment.Id
        },
        new Employee
        {
            FirstName = "Rahul",
            LastName = "Mehta",
            Email = "rahul.mehta@example.com",
            Salary = 40000,
            HireDate = new DateTime(2026, 1, 1),
            DepartmentId = itDepartment.Id
        }
    );

    await _context.SaveChangesAsync();

    // Act
    var result = await _employeeService.GetEmployeesAsync(
        search: "Rahul",
        departmentId: itDepartment.Id,
        minSalary: 50000,
        maxSalary: 70000,
        sortBy: null,
        sortOrder: null,
        page: 1,
        pageSize: 10
    );

    // Assert
    Assert.Equal(1, result.TotalRecords);
    Assert.Single(result.Employees);

    var employee = result.Employees.First();

    Assert.Equal("Rahul", employee.FirstName);
    Assert.Equal("Sharma", employee.LastName);
    Assert.Equal(60000, employee.Salary);
    Assert.Equal(itDepartment.Id, employee.DepartmentId);
}

[Fact]
public async Task GetEmployeesAsync_OutOfRangePage_ReturnsEmptyEmployees()
{
    // Arrange
    var department = new Department
    {
        Id = 1,
        Name = "IT",
        Description = "IT Department"
    };

    _context.Departments.Add(department);

    for (int i = 1; i <= 5; i++)
    {
        _context.Employees.Add(new Employee
        {
            Id = i,
            FirstName = $"Employee{i}",
            LastName = "Test",
            Email = $"employee{i}@test.com",
            Salary = 50000,
            HireDate = DateTime.Now,
            DepartmentId = 1
        });
    }

    await _context.SaveChangesAsync();

    // Act
var result = await _employeeService.GetEmployeesAsync(
    search: null,
    departmentId: null,
    minSalary: null,
    maxSalary: null,
    sortBy: null,
    sortOrder: null,
    page: 10,
    pageSize: 2
);

    // Assert
    Assert.Empty(result.Employees);
    Assert.Equal(5, result.TotalRecords);
    Assert.Equal(10, result.Page);
    Assert.Equal(2, result.PageSize);
    Assert.Equal(3, result.TotalPages);
}

[Fact]
public async Task GetEmployeesAsync_InvalidPageSize_ThrowsArgumentException()
{
    // Act & Assert
    await Assert.ThrowsAsync<ArgumentException>(() =>
        _employeeService.GetEmployeesAsync(
            search: null,
            departmentId: null,
            minSalary: null,
            maxSalary: null,
            sortBy: null,
            sortOrder: null,
            page: 1,
            pageSize: 0
        )
    );
}

[Fact]
public async Task GetEmployeesAsync_InvalidPage_ThrowsArgumentException()
{
    // Act & Assert
    await Assert.ThrowsAsync<ArgumentException>(() =>
        _employeeService.GetEmployeesAsync(
            search: null,
            departmentId: null,
            minSalary: null,
            maxSalary: null,
            sortBy: null,
            sortOrder: null,
            page: 0,
            pageSize: 10
        )
    );
}

}