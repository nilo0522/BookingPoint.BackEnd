using System.Net;
using FluentAssertions;
using HotelBooking.API.Application.Commands.Auth;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Models.DTO.Auth;
using HotelBooking.API.Services.AuthServices;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace HotelBooking.Tests.Auth;

public class LoginUserCommandHandlerTests
{
    private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
    private readonly Mock<SignInManager<ApplicationUser>> _signInManagerMock;
    private readonly Mock<IJwtService> _jwtServiceMock;
    private readonly LoginUserCommandHandler _handler;

    public LoginUserCommandHandlerTests()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();
        _userManagerMock = new Mock<UserManager<ApplicationUser>>(
            store.Object, null!, null!, null!, null!, null!, null!, null!, null!);

        _signInManagerMock = new Mock<SignInManager<ApplicationUser>>(
            _userManagerMock.Object,
            new Mock<Microsoft.AspNetCore.Http.IHttpContextAccessor>().Object,
            new Mock<IUserClaimsPrincipalFactory<ApplicationUser>>().Object,
            null!, null!, null!, null!);

        _jwtServiceMock = new Mock<IJwtService>();

        _handler = new LoginUserCommandHandler(
            _userManagerMock.Object,
            _signInManagerMock.Object,
            _jwtServiceMock.Object);
    }

    [Fact]
    public async Task Handle_EmptyEmail_ReturnsBadRequest()
    {
        var command = new LoginUserCommand(new LoginCredentialDTO
        {
            Email = "",
            Password = "Test@1234"
        });

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        result.Errors.Should().Contain("Email and Password are required.");
    }

    [Fact]
    public async Task Handle_EmptyPassword_ReturnsBadRequest()
    {
        var command = new LoginUserCommand(new LoginCredentialDTO
        {
            Email = "test@test.com",
            Password = ""
        });

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Handle_UserNotFound_ReturnsUnauthorized()
    {
        _userManagerMock
            .Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((ApplicationUser?)null);

        var command = new LoginUserCommand(new LoginCredentialDTO
        {
            Email = "nobody@test.com",
            Password = "Test@1234"
        });

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Handle_InactiveUser_ReturnsUnauthorized()
    {
        var user = new ApplicationUser
        {
            Id = "user-1",
            Email = "inactive@test.com",
            FirstName = "Test",
            LastName = "User",
            IsActive = false
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync("inactive@test.com"))
            .ReturnsAsync(user);

        var command = new LoginUserCommand(new LoginCredentialDTO
        {
            Email = "inactive@test.com",
            Password = "Test@1234"
        });

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Handle_WrongPassword_ReturnsUnauthorized()
    {
        var user = new ApplicationUser
        {
            Id = "user-1",
            Email = "test@test.com",
            FirstName = "Test",
            LastName = "User",
            IsActive = true
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync("test@test.com"))
            .ReturnsAsync(user);

        _signInManagerMock
            .Setup(x => x.CheckPasswordSignInAsync(user, "wrong", true))
            .ReturnsAsync(SignInResult.Failed);

        var command = new LoginUserCommand(new LoginCredentialDTO
        {
            Email = "test@test.com",
            Password = "wrong"
        });

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsTokenAndUserInfo()
    {
        var user = new ApplicationUser
        {
            Id = "user-1",
            Email = "john@test.com",
            FirstName = "John",
            LastName = "Doe",
            IsActive = true
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync("john@test.com"))
            .ReturnsAsync(user);

        _signInManagerMock
            .Setup(x => x.CheckPasswordSignInAsync(user, "Test@1234", true))
            .ReturnsAsync(SignInResult.Success);

        _userManagerMock
            .Setup(x => x.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { "Customer" });

        _jwtServiceMock
            .Setup(x => x.GenerateToken("user-1", "Customer"))
            .Returns("fake-jwt-token");

        var command = new LoginUserCommand(new LoginCredentialDTO
        {
            Email = "john@test.com",
            Password = "Test@1234"
        });

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.StatusCode.Should().Be(HttpStatusCode.OK);
        result.Response.Should().NotBeNull();
        result.Response!.Token.Should().Be("fake-jwt-token");
        result.Response.Email.Should().Be("john@test.com");
        result.Response.FirstName.Should().Be("John");
        result.Response.RoleType.Should().Be("Customer");
        result.Message.Should().Be("Login successful.");
    }

    [Fact]
    public async Task Handle_UserWithNoRoles_DefaultsToCustomer()
    {
        var user = new ApplicationUser
        {
            Id = "user-2",
            Email = "norole@test.com",
            FirstName = "No",
            LastName = "Role",
            IsActive = true
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync("norole@test.com"))
            .ReturnsAsync(user);

        _signInManagerMock
            .Setup(x => x.CheckPasswordSignInAsync(user, "Test@1234", true))
            .ReturnsAsync(SignInResult.Success);

        _userManagerMock
            .Setup(x => x.GetRolesAsync(user))
            .ReturnsAsync(new List<string>());

        _jwtServiceMock
            .Setup(x => x.GenerateToken("user-2", "Customer"))
            .Returns("token-norole");

        var command = new LoginUserCommand(new LoginCredentialDTO
        {
            Email = "norole@test.com",
            Password = "Test@1234"
        });

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Response!.RoleType.Should().Be("Customer");
    }
}
