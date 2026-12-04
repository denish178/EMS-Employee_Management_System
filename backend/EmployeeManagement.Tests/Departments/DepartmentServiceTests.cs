using EmployeeManagement.API.Data;
using EmployeeManagement.API.DTOs.Departments;
using EmployeeManagement.API.Models;
using EmployeeManagement.API.Services.Implementations;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Tests.Departments;

public class DepartmentServiceTests
{
    private readonly ApplicationDbContext _context;
    private readonly DepartmentService _departmentService;

    public DepartmentServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _departmentService = new DepartmentService(_context);
    }

    [Fact]
    public async Task GetDepartmentsAsync_ReturnsAllDepartments()
    {
        // Arrange
        _context.Departments.AddRange(
            new Department { Id = 1, Name = "IT", Description = "Information Technology" },
            new Department { Id = 2, Name = "HR", Description = "Human Resources" },
            new Department { Id = 3, Name = "Finance", Description = "Finance Department" }
        );

        await _context.SaveChangesAsync();

        // Act
        var result = await _departmentService.GetDepartmentsAsync();

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Contains(result, d => d.Name == "IT");
        Assert.Contains(result, d => d.Name == "HR");
        Assert.Contains(result, d => d.Name == "Finance");
        Assert.Contains(result, d => d.Name == "IT" && d.Description == "Information Technology");
    }

    [Fact]
    public async Task GetDepartmentsAsync_EmptyDatabase_ReturnsEmptyList()
    {
        // Act
        var result = await _departmentService.GetDepartmentsAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetDepartmentByIdAsync_ExistingDepartment_ReturnsDepartment()
    {
        // Arrange
        _context.Departments.Add(
            new Department { Id = 1, Name = "IT", Description = "Information Technology" }
        );

        await _context.SaveChangesAsync();

        // Act
        var result = await _departmentService.GetDepartmentByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("IT", result.Name);
        Assert.Equal("Information Technology", result.Description);
    }

    [Fact]
    public async Task GetDepartmentByIdAsync_NonExistingDepartment_ReturnsNull()
    {
        // Act
        var result = await _departmentService.GetDepartmentByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateDepartmentAsync_ValidDepartment_ReturnsCreatedDepartment()
    {
        // Arrange
        var dto = new CreateDepartmentDto
        {
            Name = "IT",
            Description = "Information Technology"
        };

        // Act
        var result = await _departmentService.CreateDepartmentAsync(dto);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Id > 0);
        Assert.Equal("IT", result.Name);
        Assert.Equal("Information Technology", result.Description);

        var savedDepartment = await _context.Departments
            .FirstOrDefaultAsync(d => d.Id == result.Id);

        Assert.NotNull(savedDepartment);
        Assert.Equal("IT", savedDepartment.Name);
    }

    [Fact]
    public async Task CreateDepartmentAsync_DuplicateName_ThrowsException()
    {
        // Arrange
        _context.Departments.Add(
            new Department { Id = 1, Name = "IT", Description = "IT Department" }
        );

        await _context.SaveChangesAsync();

        var dto = new CreateDepartmentDto
        {
            Name = "IT",
            Description = "Another IT Department"
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _departmentService.CreateDepartmentAsync(dto)
        );
    }

    [Fact]
    public async Task UpdateDepartmentAsync_ExistingDepartment_ReturnsUpdatedDepartment()
    {
        // Arrange
        _context.Departments.Add(
            new Department { Id = 1, Name = "IT", Description = "Old Description" }
        );

        await _context.SaveChangesAsync();

        var dto = new UpdateDepartmentDto
        {
            Name = "Technology",
            Description = "Updated Technology Department"
        };

        // Act
        var result = await _departmentService.UpdateDepartmentAsync(1, dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Technology", result.Name);
        Assert.Equal("Updated Technology Department", result.Description);
    }

    [Fact]
    public async Task UpdateDepartmentAsync_NonExistingDepartment_ReturnsNull()
    {
        // Arrange
        var dto = new UpdateDepartmentDto
        {
            Name = "Technology",
            Description = "Technology Department"
        };

        // Act
        var result = await _departmentService.UpdateDepartmentAsync(999, dto);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateDepartmentAsync_DuplicateName_ThrowsException()
    {
        // Arrange
        _context.Departments.AddRange(
            new Department { Id = 1, Name = "IT", Description = "IT Department" },
            new Department { Id = 2, Name = "HR", Description = "HR Department" }
        );

        await _context.SaveChangesAsync();

        var dto = new UpdateDepartmentDto
        {
            Name = "IT",
            Description = "Updated HR Description"
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _departmentService.UpdateDepartmentAsync(2, dto)
        );
    }

    [Fact]
    public async Task DeleteDepartmentAsync_ExistingDepartment_ReturnsTrue()
    {
        // Arrange
        _context.Departments.Add(
            new Department { Id = 1, Name = "IT", Description = "IT Department" }
        );

        await _context.SaveChangesAsync();

        // Act
        var result = await _departmentService.DeleteDepartmentAsync(1);

        // Assert
        Assert.True(result);

        var deletedDepartment = await _context.Departments
            .FirstOrDefaultAsync(d => d.Id == 1);

        Assert.Null(deletedDepartment);
    }

    [Fact]
    public async Task DeleteDepartmentAsync_NonExistingDepartment_ReturnsFalse()
    {
        // Act
        var result = await _departmentService.DeleteDepartmentAsync(999);

        // Assert
        Assert.False(result);
    }
}