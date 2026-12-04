using EmployeeManagement.API.Data;
using EmployeeManagement.API.DTOs.Departments;
using EmployeeManagement.API.Models;
using EmployeeManagement.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.API.Services.Implementations;

public class DepartmentService : IDepartmentService
{
    private readonly ApplicationDbContext _context;

    public DepartmentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<DepartmentResponseDto>> GetDepartmentsAsync()
    {
        var departments = await _context.Departments.ToListAsync();

        return departments.Select(d => new DepartmentResponseDto
        {
            Id = d.Id,
            Name = d.Name,
            Description = d.Description
        }).ToList();
    }

    public async Task<DepartmentResponseDto?> GetDepartmentByIdAsync(int id)
    {
        var department = await _context.Departments
            .FirstOrDefaultAsync(d => d.Id == id);

        if (department == null)
        {
            return null;
        }

        return new DepartmentResponseDto
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description
        };
    }

    public async Task<DepartmentResponseDto> CreateDepartmentAsync(
        CreateDepartmentDto dto)
    {
        var existingDepartment = await _context.Departments
            .FirstOrDefaultAsync(d => d.Name == dto.Name);

        if (existingDepartment != null)
        {
            throw new InvalidOperationException(
                "Department with this name already exists.");
        }

        var department = new Department
        {
            Name = dto.Name,
            Description = dto.Description
        };

        _context.Departments.Add(department);

        await _context.SaveChangesAsync();

        return new DepartmentResponseDto
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description
        };
    }

    public async Task<DepartmentResponseDto?> UpdateDepartmentAsync(
        int id,
        UpdateDepartmentDto dto)
    {
        var department = await _context.Departments
            .FirstOrDefaultAsync(d => d.Id == id);

        if (department == null)
        {
            return null;
        }

        var existingDepartment = await _context.Departments
            .FirstOrDefaultAsync(d => d.Name == dto.Name && d.Id != id);

        if (existingDepartment != null)
        {
            throw new InvalidOperationException(
                "Department with this name already exists.");
        }

        department.Name = dto.Name;
        department.Description = dto.Description;

        await _context.SaveChangesAsync();

        return new DepartmentResponseDto
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description
        };
    }

    public async Task<bool> DeleteDepartmentAsync(int id)
    {
        var department = await _context.Departments
            .FirstOrDefaultAsync(d => d.Id == id);

        if (department == null)
        {
            return false;
        }

        _context.Departments.Remove(department);

        await _context.SaveChangesAsync();

        return true;
    }
}