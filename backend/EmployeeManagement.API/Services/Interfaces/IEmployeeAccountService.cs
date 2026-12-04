
using EmployeeManagement.API.DTOs.Employees;

namespace EmployeeManagement.API.Services.Interfaces;

public interface IEmployeeAccountService
{
    Task<CreateEmployeeAccountResponseDto> CreateEmployeeAccountAsync(
        CreateEmployeeDto dto);
}
