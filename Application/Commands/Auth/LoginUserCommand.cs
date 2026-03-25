using HotelBooking.API.Application;
using HotelBooking.API.Models.DTO.Auth;
using MediatR;

namespace HotelBooking.API.Application.Commands.Auth;

public record LoginUserCommand(LoginCredentialDTO Login)
    : IRequest<CommandResult<LoginUserDTO>>;
