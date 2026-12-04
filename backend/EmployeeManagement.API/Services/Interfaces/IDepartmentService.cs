using EmployeeManagement.API.DTOs.Departments;

namespace EmployeeManagement.API.Services.Interfaces;

public interface IDepartmentService
{
    Task<List<DepartmentResponseDto>> GetDepartmentsAsync();

    Task<DepartmentResponseDto?> GetDepartmentByIdAsync(int id);

    Task<DepartmentResponseDto> CreateDepartmentAsync(
        CreateDepartmentDto dto);

    Task<DepartmentResponseDto?> UpdateDepartmentAsync(
        int id,
        UpdateDepartmentDto dto);

    Task<bool> DeleteDepartmentAsync(int id);
}