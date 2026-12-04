using EmployeeManagement.API.DTOs.Employees;

namespace EmployeeManagement.API.Services.Interfaces;

public interface IEmployeeService
{
    Task<EmployeePaginationResponseDto> GetEmployeesAsync(
    string? search,
    int? departmentId,
    decimal? minSalary,
    decimal? maxSalary,
    string? sortBy,
    string? sortOrder,
    int page,
    int pageSize);

    Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int id);

    Task<EmployeeResponseDto> CreateEmployeeAsync(CreateEmployeeDto dto);

    Task<EmployeeResponseDto?> UpdateEmployeeAsync(
        int id,
        UpdateEmployeeDto dto);

    Task<bool> DeleteEmployeeAsync(int id);
}