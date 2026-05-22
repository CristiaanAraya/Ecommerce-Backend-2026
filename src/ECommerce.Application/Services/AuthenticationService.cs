using AutoMapper;
using BC = BCrypt.Net.BCrypt;
using ECommerce.Application.DTOs;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;

namespace ECommerce.Application.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IMapper _mapper;

    public AuthenticationService(IUnitOfWork unitOfWork, IJwtTokenService jwtTokenService, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _jwtTokenService = jwtTokenService;
        _mapper = mapper;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _unitOfWork.Users.GetByEmailAsync(request.Email);
        
        if (user == null || !BC.Verify(request.Password, user.PasswordHash) || !user.IsActive)
        {
            return new AuthResponse
            {
                Success = false,
                Message = "Email o contraseña inválidos"
            };
        }

        user = await _unitOfWork.Users.GetByIdWithRolesAsync(user.Id);

        var accessToken = _jwtTokenService.GenerateAccessToken(user);
        var refreshToken = _jwtTokenService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);

        await _unitOfWork.Users.UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return new AuthResponse
        {
            Success = true,
            Message = "Login exitoso",
            User = _mapper.Map<UserAuthDto>(user),
            AccessToken = accessToken,
            RefreshToken = refreshToken
        };
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var existingUser = await _unitOfWork.Users.GetByEmailAsync(request.Email);
        if (existingUser != null)
        {
            return new AuthResponse
            {
                Success = false,
                Message = "El email ya está registrado"
            };
        }

        var userRole = await _unitOfWork.Roles.GetByNameAsync("user");
        if (userRole == null)
        {
            userRole = new Role { Name = "user", Description = "Usuario estándar" };
            await _unitOfWork.Roles.AddAsync(userRole);
            await _unitOfWork.SaveChangesAsync();
            userRole = await _unitOfWork.Roles.GetByNameAsync("user");
        }

        var user = new User
        {
            Email = request.Email,
            PasswordHash = BC.HashPassword(request.Password),
            FirstName = request.FirstName,
            LastName = request.LastName,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            Roles = new List<Role> { userRole }
        };

        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        user = await _unitOfWork.Users.GetByIdWithRolesAsync(user.Id);

        var accessToken = _jwtTokenService.GenerateAccessToken(user);
        var refreshToken = _jwtTokenService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);

        await _unitOfWork.Users.UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return new AuthResponse
        {
            Success = true,
            Message = "Registro exitoso",
            User = _mapper.Map<UserAuthDto>(user),
            AccessToken = accessToken,
            RefreshToken = refreshToken
        };
    }

    public async Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request)
    {
        var user = await _unitOfWork.Users.GetAllAsync();
        var userWithRefreshToken = user.FirstOrDefault(u => 
            u.RefreshToken == request.RefreshToken && 
            u.RefreshTokenExpiry > DateTime.UtcNow);

        if (userWithRefreshToken == null)
        {
            return new AuthResponse
            {
                Success = false,
                Message = "Refresh token inválido o expirado"
            };
        }

        userWithRefreshToken = await _unitOfWork.Users.GetByIdWithRolesAsync(userWithRefreshToken.Id);

        var accessToken = _jwtTokenService.GenerateAccessToken(userWithRefreshToken);
        var newRefreshToken = _jwtTokenService.GenerateRefreshToken();

        userWithRefreshToken.RefreshToken = newRefreshToken;
        userWithRefreshToken.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);

        await _unitOfWork.Users.UpdateAsync(userWithRefreshToken);
        await _unitOfWork.SaveChangesAsync();

        return new AuthResponse
        {
            Success = true,
            Message = "Token renovado",
            User = _mapper.Map<UserAuthDto>(userWithRefreshToken),
            AccessToken = accessToken,
            RefreshToken = newRefreshToken
        };
    }
}
