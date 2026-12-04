
using EmployeeManagement.API.Data;
using EmployeeManagement.API.DTOs.Employees;
using EmployeeManagement.API.Helpers;
using EmployeeManagement.API.Models;
using EmployeeManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.API.Services.Implementations;

public class EmployeeAccountService : IEmployeeAccountService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public EmployeeAccountService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<CreateEmployeeAccountResponseDto>
        CreateEmployeeAccountAsync(CreateEmployeeDto dto)
    {
        // Check duplicate employee email
        var employeeExists = await _context.Employees
            .AnyAsync(e => e.Email == dto.Email);

        if (employeeExists)
        {
            throw new InvalidOperationException(
                "Employee with this email already exists.");
        }

        // Check duplicate Identity email
        var userExists = await _userManager.FindByEmailAsync(dto.Email);

        if (userExists != null)
        {
            throw new InvalidOperationException(
                "An account with this email already exists.");
        }

        // Validate department
        var departmentExists = await _context.Departments
            .AnyAsync(d => d.Id == dto.DepartmentId);

        if (!departmentExists)
        {
            throw new InvalidOperationException("Department not found.");
        }

        // Generate temporary password
        var temporaryPassword =
            TemporaryPasswordGenerator.Generate();

        // Start database transaction
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            // Create Identity user
            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                PhoneNumber = dto.Phone,
                MustChangePassword = true
            };

            var createResult = await _userManager.CreateAsync(
                user, temporaryPassword);

            if (!createResult.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    createResult.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"Account creation failed: {errors}");
            }

            // Assign default User role
            var roleResult = await _userManager.AddToRoleAsync(
                user, "User");

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Unable to assign User role.");
            }

            // Create Employee linked to Identity account
            var employee = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Salary = dto.Salary,
                HireDate = dto.HireDate,
                DepartmentId = dto.DepartmentId,
                ApplicationUserId = user.Id
            };

            _context.Employees.Add(employee);

            await _context.SaveChangesAsync();

            // Fetch employee with department
            var createdEmployee = await _context.Employees
                .Include(e => e.Department)
                .FirstAsync(e => e.Id == employee.Id);

            await transaction.CommitAsync();

            // Return employee details and temporary password
            return new CreateEmployeeAccountResponseDto
            {
                Employee = new EmployeeResponseDto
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
                },
                TemporaryPassword = temporaryPassword
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
