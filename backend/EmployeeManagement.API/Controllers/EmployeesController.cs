using EmployeeManagement.API.DTOs.Employees;
using EmployeeManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace EmployeeManagement.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;
    private readonly IEmployeeAccountService _employeeAccountService;

    public EmployeesController(
    IEmployeeService employeeService,
    IEmployeeAccountService employeeAccountService)
{
    _employeeService = employeeService;
    _employeeAccountService = employeeAccountService;
}
    [Authorize(Roles = "User,Admin")]
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetEmployees(
        string? search,
        int? departmentId,
        decimal? minSalary,
        decimal? maxSalary,
        string? sortBy,
        string? sortOrder,
        int page = 1,
        int pageSize = 10)
    {
        // Validate pagination parameters
        if (page < 1)
        {
            return BadRequest(new
            {
                message = "Page number must be greater than 0."
            });
        }

        if (pageSize < 1 || pageSize > 100)
        {
            return BadRequest(new
            {
                message = "Page size must be between 1 and 100."
            });
        }

        var result = await _employeeService.GetEmployeesAsync(
            search,
            departmentId,
            minSalary,
            maxSalary,
            sortBy,
            sortOrder,
            page,
            pageSize);

        return Ok(result);
    }

    [Authorize(Roles = "User,Admin")]
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(EmployeeResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEmployeeById(int id)
    {
        var employee = await _employeeService.GetEmployeeByIdAsync(id);

        if (employee == null)
        {
            return NotFound();
        }

        return Ok(employee);
    }


[Authorize(Roles = "Admin")]
[HttpPost]
[ProducesResponseType(typeof(CreateEmployeeAccountResponseDto), StatusCodes.Status201Created)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status409Conflict)]
public async Task<IActionResult> CreateEmployee(CreateEmployeeDto dto)
{
    try
    {
        var result = await _employeeAccountService
            .CreateEmployeeAccountAsync(dto);

        return CreatedAtAction(
            nameof(GetEmployeeById),
            new { id = result.Employee.Id },
            result);
    }
    catch (InvalidOperationException ex)
    {
        if (ex.Message.Contains("already exists"))
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }

        return BadRequest(new
        {
            message = ex.Message
        });
    }
}

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(EmployeeResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateEmployee(
        int id,
        UpdateEmployeeDto dto)
    {
        try
        {
            var employee = await _employeeService.UpdateEmployeeAsync(id, dto);

            if (employee == null)
            {
                return NotFound();
            }

            return Ok(employee);
        }
        catch (InvalidOperationException ex)
        {
            if (ex.Message.Contains("already exists"))
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }

            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        var deleted = await _employeeService.DeleteEmployeeAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}