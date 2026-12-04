using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using EmployeeManagement.API.DTOs.Auth;
using EmployeeManagement.API.Models;
using EmployeeManagement.API.Services.Implementations;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Moq;
using EmployeeManagement.API.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Tests.Auth;

public class AuthServiceTests
{
    private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
    private readonly IConfiguration _configuration;
    private readonly AuthService _authService;
    private readonly ApplicationDbContext _context;

    public AuthServiceTests()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();

        _userManagerMock = new Mock<UserManager<ApplicationUser>>(
            store.Object,
            null!, null!, null!, null!, null!, null!, null!, null!);

        var settings = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = "ThisIsATestSecretKeyForJwtTokenGeneration123456",
            ["Jwt:Issuer"] = "EmployeeManagementAPI",
            ["Jwt:Audience"] = "EmployeeManagementClient",
            ["Jwt:ExpiresInMinutes"] = "60"
        };

        _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();


        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
    .UseInMemoryDatabase(Guid.NewGuid().ToString())
    .Options;

_context = new ApplicationDbContext(options);

        _authService = new AuthService(
            _userManagerMock.Object,
            _configuration,
            _context);
    }

    [Fact]
    public async Task RegisterAsync_ShouldRegisterUserAndReturnToken()
    {
        // Arrange
        var dto = new RegisterDto
        {
            UserName = "rahul",
            Email = "rahul@test.com",
            Password = "Rahul@2026",
            ConfirmPassword = "Rahul@2026"
        };

        ApplicationUser? createdUser = null;

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync((ApplicationUser?)null);

        _userManagerMock
            .Setup(x => x.CreateAsync(
                It.IsAny<ApplicationUser>(), dto.Password))
            .Callback<ApplicationUser, string>((user, _) =>
                createdUser = user)
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock
            .Setup(x => x.IsInRoleAsync(
                It.IsAny<ApplicationUser>(), "User"))
            .ReturnsAsync(false);

        _userManagerMock
            .Setup(x => x.AddToRoleAsync(
                It.IsAny<ApplicationUser>(), "User"))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock
            .Setup(x => x.GetRolesAsync(
                It.IsAny<ApplicationUser>()))
            .ReturnsAsync(new List<string> { "User" });

        // Act
        var result = await _authService.RegisterAsync(dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("rahul", result.UserName);
        Assert.Equal(dto.Email, result.Email);
        Assert.Contains("User", result.Roles);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));

        var token = new JwtSecurityTokenHandler()
            .ReadJwtToken(result.Token);

        Assert.Equal("EmployeeManagementAPI", token.Issuer);
        Assert.Equal("EmployeeManagementClient",
            token.Audiences.First());

        Assert.NotNull(createdUser);
        _userManagerMock.Verify(
            x => x.AddToRoleAsync(createdUser!, "User"),
            Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_ShouldThrowException_WhenEmailAlreadyExists()
    {
        // Arrange
        var dto = new RegisterDto
        {
            UserName = "rahul",
            Email = "existing@test.com",
            Password = "Rahul@2026",
            ConfirmPassword = "Rahul@2026"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync(new ApplicationUser
            {
                UserName = "existing",
                Email = dto.Email
            });

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _authService.RegisterAsync(dto));

        Assert.Equal("Email is already registered.",
            exception.Message);

        _userManagerMock.Verify(
            x => x.CreateAsync(
                It.IsAny<ApplicationUser>(), It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_ShouldThrowException_WhenUserCreationFails()
    {
        // Arrange
        var dto = new RegisterDto
        {
            UserName = "rahul",
            Email = "rahul@test.com",
            Password = "weak",
            ConfirmPassword = "weak"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync((ApplicationUser?)null);

        _userManagerMock
            .Setup(x => x.CreateAsync(
                It.IsAny<ApplicationUser>(), dto.Password))
            .ReturnsAsync(IdentityResult.Failed(
                new IdentityError { Description = "Password is too weak." }));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _authService.RegisterAsync(dto));

        Assert.Contains("Password is too weak.", exception.Message);
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnToken_WhenCredentialsAreValid()
    {
        // Arrange
        var dto = new LoginDto
        {
            Email = "rahul@test.com",
            Password = "Rahul@2026"
        };

        var user = new ApplicationUser
        {
            Id = "user-123",
            UserName = "rahul",
            Email = dto.Email
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.CheckPasswordAsync(user, dto.Password))
            .ReturnsAsync(true);

        _userManagerMock
            .Setup(x => x.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { "User" });

        // Act
        var result = await _authService.LoginAsync(dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(user.Id, result.UserId);
        Assert.Equal(user.Email, result.Email);
        Assert.Contains("User", result.Roles);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
    }

    [Fact]
    public async Task LoginAsync_ShouldThrowException_WhenUserDoesNotExist()
    {
        // Arrange
        var dto = new LoginDto
        {
            Email = "unknown@test.com",
            Password = "Wrong@2026"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync((ApplicationUser?)null);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _authService.LoginAsync(dto));

        _userManagerMock.Verify(
            x => x.CheckPasswordAsync(
                It.IsAny<ApplicationUser>(), It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task LoginAsync_ShouldThrowException_WhenPasswordIsInvalid()
    {
        // Arrange
        var dto = new LoginDto
        {
            Email = "rahul@test.com",
            Password = "Wrong@2026"
        };

        var user = new ApplicationUser
        {
            UserName = "rahul",
            Email = dto.Email
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(dto.Email))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.CheckPasswordAsync(user, dto.Password))
            .ReturnsAsync(false);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _authService.LoginAsync(dto));
    }
}