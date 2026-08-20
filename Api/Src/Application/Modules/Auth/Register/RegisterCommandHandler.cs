using Application.Shared.Contracts.Authentication.Jwt;
using Application.Shared.Contracts.Cqrs;
using Domain.Shared.Results;
using Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.Modules.Auth.Register;

internal sealed class RegisterCommandHandler(
    UserManager<User> userManager,
    IJwtTokenService tokenService): ICommandHandler<RegisterCommand, RegisterResponse>
{
    public async Task<Result<RegisterResponse>> Handle(RegisterCommand command, CancellationToken ct)
    {
        var isExist = await userManager.Users.AnyAsync(u => u.Email == command.Email, ct);
        if (isExist)
            return UserErrorDescriber.EmailAlreadyExists;

        var user = Mapper.ToUser(command);
        var result = await userManager.CreateAsync(user, command.Password);
        if (!result.Succeeded)
            return UserErrorDescriber.FromErrors(result.Errors);
        
        var jwtClaims = Mapper.ToJwtClaims(user);
        var token = tokenService.GenerateToken(jwtClaims);

        return Mapper.ToCreateUserResponse(user, token);
    }
    
    private static class Mapper{
        public static User ToUser(RegisterCommand command) => new()
        {
            Id = Guid.CreateVersion7(),
            UserName = command.Email,
            Email = command.Email,
            FirstName = command.FirstName,
            LastName = command.LasName
        };
        
        public static JwtClaims ToJwtClaims(User user) => new(
            UserId: user.Id,
            Email: user.Email!,
            Roles: []);

        public static RegisterResponse ToCreateUserResponse(User user, JwtToken token) => new RegisterResponse(
            $"{user.FirstName} {user.LastName}",
            user.Email!,
            token);
    }
}
