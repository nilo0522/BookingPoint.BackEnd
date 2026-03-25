using System.Net;
using FluentAssertions;
using HotelBooking.API.Application.Commands.Auth;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Models.DTO.Auth;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace HotelBooking.Tests.Auth;

public class RegisterUserCommandHandlerTests
{
    private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
    private readonly RegisterUserCommandHandler _handler;

    public RegisterUserCommandHandlerTests()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();
        _userManagerMock = new Mock<UserManager<ApplicationUser>>(
            store.Object, null!, null!, null!, null!, null!, null!, null!, null!);

        _handler = new RegisterUserCommandHandler(_userManagerMock.Object);
    }

    [Fact]
    public async Task Handle_EmailAlreadyExists_ReturnsBadRequest()
    {
        _userManagerMock
            .Setup(x => x.FindByEmailAsync("existing@test.com"))
            .ReturnsAsync(new ApplicationUser { Email = "existing@test.com" });

        var command = new RegisterUserCommand(new RegisterUserDTO
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "existing@test.com",
            Password = "Test@1234"
        });

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        result.Errors.Should().Contain("An account with this email already exists.");
    }

    [Fact]
    public async Task Handle_CreateFails_ReturnsValidationErrors()
    {
        _userManagerMock
            .Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((ApplicationUser?)null);

        _userManagerMock
            .Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), "weak"))
            .ReturnsAsync(IdentityResult.Failed(
                new IdentityError { Description = "Password too weak." }));

        var command = new RegisterUserCommand(new RegisterUserDTO
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "new@test.com",
            Password = "weak"
        });

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        result.Errors.Should().Contain("Password too weak.");
    }

    [Fact]
    public async Task Handle_ValidRegistration_ReturnsCreatedWithUserInfo()
    {
        _userManagerMock
            .Setup(x => x.FindByEmailAsync("john@test.com"))
            .ReturnsAsync((ApplicationUser?)null);

        _userManagerMock
            .Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), "Test@1234"))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock
            .Setup(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), "Customer"))
            .ReturnsAsync(IdentityResult.Success);

        var command = new RegisterUserCommand(new RegisterUserDTO
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john@test.com",
            Password = "Test@1234"
        });

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.StatusCode.Should().Be(HttpStatusCode.Created);
        result.Response.Should().NotBeNull();
        result.Response!.Email.Should().Be("john@test.com");
        result.Response.FirstName.Should().Be("John");
        result.Response.LastName.Should().Be("Doe");
        result.Message.Should().Be("Registration successful.");
    }

    [Fact]
    public async Task Handle_ValidRegistration_AssignsCustomerRole()
    {
        _userManagerMock
            .Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((ApplicationUser?)null);

        _userManagerMock
            .Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock
            .Setup(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), "Customer"))
            .ReturnsAsync(IdentityResult.Success);

        var command = new RegisterUserCommand(new RegisterUserDTO
        {
            FirstName = "Jane",
            LastName = "Doe",
            Email = "jane@test.com",
            Password = "Test@1234"
        });

        await _handler.Handle(command, CancellationToken.None);

        _userManagerMock.Verify(
            x => x.AddToRoleAsync(
                It.IsAny<ApplicationUser>(),
                "Customer"),
            Times.Once);
    }
}
