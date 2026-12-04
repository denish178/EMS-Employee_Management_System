
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.API.Models;

public class ApplicationUser : IdentityUser
{
    [StringLength(150)]
    public string? FullName { get; set; }

    public bool MustChangePassword { get; set; } = false;
}
