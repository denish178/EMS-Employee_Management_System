using EmployeeManagement.API.Data;
using EmployeeManagement.API.DTOs.Employees;
using EmployeeManagement.API.Models;
using EmployeeManagement.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace EmployeeManagement.API.Services.Implementations;

public class EmployeeService : IEmployeeService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public EmployeeService(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager)
{
    _context = context;
    _userManager = userManager;
}
// GET ALL EMPLOYEES
public async Task<EmployeePaginationResponseDto> GetEmployeesAsync(
    string? search,
    int? departmentId,
    decimal? minSalary,
    decimal? maxSalary,
    string? sortBy,
    string? sortOrder,
    int page,
    int pageSize)
{

    if (page < 1)
{
    throw new ArgumentException("Page must be greater than 0.", nameof(page));
}

if (pageSize < 1)
{
    throw new ArgumentException("PageSize must be greater than 0.", nameof(pageSize));
}
    var query = _context.Employees
        .Include(e => e.Department)
        .AsQueryable();

    // Search filter
    if (!string.IsNullOrWhiteSpace(search))
    {
        query = query.Where(e =>
            e.FirstName.Contains(search) ||
            e.LastName.Contains(search) ||
            e.Email.Contains(search));
    }

    // Department filter
    if (departmentId.HasValue)
    {
    query = query.Where(e => e.DepartmentId == departmentId.Value);
    }

    if (minSalary.HasValue)
    {
    query = query.Where(e => e.Salary >= minSalary.Value);
    }

    if (maxSalary.HasValue)
    {
    query = query.Where(e => e.Salary <= maxSalary.Value);
    }

    // Sorting
    var isDescending = sortOrder?.ToLower() == "desc";

    query = sortBy?.ToLower() switch
    {
    "firstname" => isDescending
        ? query.OrderByDescending(e => e.FirstName)
        : query.OrderBy(e => e.FirstName),

    "lastname" => isDescending
        ? query.OrderByDescending(e => e.LastName)
        : query.OrderBy(e => e.LastName),

    "salary" => isDescending
        ? query.OrderByDescending(e => e.Salary)
        : query.OrderBy(e => e.Salary),

    "hiredate" => isDescending
        ? query.OrderByDescending(e => e.HireDate)
        : query.OrderBy(e => e.HireDate),

    "department" => isDescending
        ? query.OrderByDescending(e => e.Department!.Name)
        : query.OrderBy(e => e.Department!.Name),

    _ => query.OrderBy(e => e.Id)
    };

    // Count records before pagination
    var totalRecords = await query.CountAsync();

    // Pagination
    var employees = await query
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    // Entity -> DTO mapping
    var employeeDtos = employees.Select(e => new EmployeeResponseDto
    {
        Id = e.Id,
        FirstName = e.FirstName,
        LastName = e.LastName,
        Email = e.Email,
        Phone = e.Phone,
        Salary = e.Salary,
        HireDate = e.HireDate,
        DepartmentId = e.DepartmentId,
        DepartmentName = e.Department?.Name
    }).ToList();

    // Calculate total pages
    var totalPages = (int)Math.Ceiling(
        (double)totalRecords / pageSize);

    // Return pagination response DTO
    return new EmployeePaginationResponseDto
    {
        Page = page,
        PageSize = pageSize,
        TotalRecords = totalRecords,
        TotalPages = totalPages,
        Employees = employeeDtos
    };
}

// GET EMPLOYEE BY ID
    public async Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int id)
{
    var employee = await _context.Employees
        .Include(e => e.Department)
        .FirstOrDefaultAsync(e => e.Id == id);

    if (employee == null)
    {
        return null;
    }

    var employeeDto = new EmployeeResponseDto
    {
        Id = employee.Id,
        FirstName = employee.FirstName,
        LastName = employee.LastName,
        Email = employee.Email,
        Phone = employee.Phone,
        Salary = employee.Salary,
        HireDate = employee.HireDate,
        DepartmentId = employee.DepartmentId,
        DepartmentName = employee.Department?.Name
    };

    return employeeDto;
}

// CREATE EMPLOYEE
    public async Task<EmployeeResponseDto> CreateEmployeeAsync(CreateEmployeeDto dto)
{
    // Check if department exists
    var departmentExists = await _context.Departments
        .AnyAsync(d => d.Id == dto.DepartmentId);

    if (!departmentExists)
    {
        throw new InvalidOperationException("Department not found.");
    }

    // Check duplicate email
    var emailExists = await _context.Employees
        .AnyAsync(e => e.Email == dto.Email);

    if (emailExists)
    {
        throw new InvalidOperationException("Employee with this email already exists.");
    }

    // DTO -> Entity mapping
    var employee = new Employee
    {
        FirstName = dto.FirstName,
        LastName = dto.LastName,
        Email = dto.Email,
        Phone = dto.Phone,
        Salary = dto.Salary,
        HireDate = dto.HireDate,
        DepartmentId = dto.DepartmentId
    };

    _context.Employees.Add(employee);

    await _context.SaveChangesAsync();

    // Fetch employee with Department
    var createdEmployee = await _context.Employees
        .Include(e => e.Department)
        .FirstAsync(e => e.Id == employee.Id);

    // Entity -> DTO mapping
    var responseDto = new EmployeeResponseDto
    {
        Id = createdEmployee.Id,
        FirstName = createdEmployee.FirstName,
        LastName = createdEmployee.LastName,
        Email = createdEmployee.Email,
        Phone = createdEmployee.Phone,
        Salary = createdEmployee.Salary,
        HireDate = createdEmployee.HireDate,
        DepartmentId = createdEmployee.DepartmentId,
        DepartmentName = createdEmployee.Department?.Name
    };

    return responseDto;
}


// UPDATE EMPLOYEE
public async Task<EmployeeResponseDto?> UpdateEmployeeAsync(
    int id,
    UpdateEmployeeDto dto)
{
    var employee = await _context.Employees.FindAsync(id);

    if (employee == null)
    {
        return null;
    }

    var departmentExists = await _context.Departments
        .AnyAsync(d => d.Id == dto.DepartmentId);

    if (!departmentExists)
    {
        throw new InvalidOperationException("Department not found.");
    }

    var emailExists = await _context.Employees
        .AnyAsync(e => e.Email == dto.Email && e.Id != id);

    if (emailExists)
    {
        throw new InvalidOperationException(
            "Employee with this email already exists.");
    }

    await using var transaction =
        await _context.Database.BeginTransactionAsync();

    try
    {
        // Synchronize linked Identity account email
        if (!string.IsNullOrEmpty(employee.ApplicationUserId))
        {
            var user = await _userManager.FindByIdAsync(
                employee.ApplicationUserId);

            if (user != null && user.Email != dto.Email)
            {
                var existingUser = await _userManager.FindByEmailAsync(
                    dto.Email);

                if (existingUser != null && existingUser.Id != user.Id)
                {
                    throw new InvalidOperationException(
                        "User with this email already exists.");
                }

                user.Email = dto.Email;
                user.UserName = dto.Email;

                var identityResult = await _userManager.UpdateAsync(user);

                if (!identityResult.Succeeded)
                {
                    var errors = string.Join(
                        ", ",
                        identityResult.Errors.Select(e => e.Description));

                    throw new InvalidOperationException(errors);
                }
            }
        }

        // Update employee properties
        employee.FirstName = dto.FirstName;
        employee.LastName = dto.LastName;
        employee.Email = dto.Email;
        employee.Phone = dto.Phone;
        employee.Salary = dto.Salary;
        employee.HireDate = dto.HireDate;
        employee.DepartmentId = dto.DepartmentId;

        await _context.SaveChangesAsync();

        var updatedEmployee = await _context.Employees
            .Include(e => e.Department)
            .FirstAsync(e => e.Id == id);

        var responseDto = new EmployeeResponseDto
        {
            Id = updatedEmployee.Id,
            FirstName = updatedEmployee.FirstName,
            LastName = updatedEmployee.LastName,
            Email = updatedEmployee.Email,
            Phone = updatedEmployee.Phone,
            Salary = updatedEmployee.Salary,
            HireDate = updatedEmployee.HireDate,
            DepartmentId = updatedEmployee.DepartmentId,
            DepartmentName = updatedEmployee.Department?.Name
        };

        await transaction.CommitAsync();

        return responseDto;
    }
    catch
    {
        await transaction.RollbackAsync();
        throw;
    }
}


// DELETE EMPLOYEE

public async Task<bool> DeleteEmployeeAsync(int id)
{
    var employee = await _context.Employees.FindAsync(id);

    if (employee == null)
    {
        return false;
    }

    await using var transaction =
        await _context.Database.BeginTransactionAsync();

    try
    {
        if (!string.IsNullOrEmpty(employee.ApplicationUserId))
        {
            var user = await _userManager.FindByIdAsync(
                employee.ApplicationUserId);

            if (user != null)
            {
                var result = await _userManager.DeleteAsync(user);

                if (!result.Succeeded)
                {
                    var errors = string.Join(
                        ", ",
                        result.Errors.Select(e => e.Description));

                    throw new InvalidOperationException(
                        $"Unable to delete employee account: {errors}");
                }
            }
        }

        _context.Employees.Remove(employee);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return true;
    }
    catch
    {
        await transaction.RollbackAsync();
        throw;
    }
}

}