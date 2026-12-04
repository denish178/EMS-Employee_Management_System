
namespace EmployeeManagement.API.DTOs.Employees;

public class CreateEmployeeAccountResponseDto
{
    public EmployeeResponseDto Employee { get; set; } = new();

    public string TemporaryPassword { get; set; } = string.Empty;
}
