namespace EmployeeManagement.API.DTOs.Employees;

public class EmployeePaginationResponseDto
{
    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalRecords { get; set; }

    public int TotalPages { get; set; }

    public IEnumerable<EmployeeResponseDto> Employees { get; set; } = [];
}