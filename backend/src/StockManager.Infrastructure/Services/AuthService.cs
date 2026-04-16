using Microsoft.AspNetCore.Identity;
using StockManager.Application.Contracts.Auth;
using StockManager.Application.Interfaces;
using StockManager.Domain.Exceptions;
using StockManager.Infrastructure.Authentication;
using StockManager.Infrastructure.Identity;

namespace StockManager.Infrastructure.Services;

public sealed class AuthService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    JwtTokenGenerator tokenGenerator) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var existingUser = await userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
        {
            throw new DomainException("Já existe um usuário cadastrado com este e-mail.");
        }

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            throw new DomainException(string.Join(" ", result.Errors.Select(x => x.Description)));
        }

        return tokenGenerator.GenerateToken(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            throw new DomainException("Credenciais inválidas.");
        }

        var result = await signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (!result.Succeeded)
        {
            throw new DomainException("Credenciais inválidas.");
        }

        return tokenGenerator.GenerateToken(user);
    }
}
