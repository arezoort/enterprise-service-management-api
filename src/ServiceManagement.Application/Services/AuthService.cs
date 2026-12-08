using ServiceManagement.Application.DTOs;
using ServiceManagement.Application.Exceptions;
using ServiceManagement.Application.Interfaces;
using ServiceManagement.Domain.Entities;

namespace ServiceManagement.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
    }

    public async Task<AuthResponseDto> RegisterAsync(
        RegisterUserDto dto,
        CancellationToken cancellationToken = default)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await _userRepository.ExistsByEmailAsync(
            email, cancellationToken))
        {
            throw new ConflictException(
                "Email is already registered.");
        }

        var passwordHash =
            _passwordHasher.HashPassword(dto.Password);

        var user = new User(
            dto.FullName,
            email,
            passwordHash);

        await _userRepository.AddAsync(
            user, cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return CreateAuthResponse(user);
    }

    public async Task<AuthResponseDto> LoginAsync(
        LoginDto dto,
        CancellationToken cancellationToken = default)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var user = await _userRepository.GetByEmailAsync(
            email, cancellationToken);

        if (user == null ||
            !user.IsActive ||
            !_passwordHasher.VerifyPassword(
                dto.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        return CreateAuthResponse(user);
    }

    private AuthResponseDto CreateAuthResponse(User user)
    {
        var token = _tokenService.GenerateToken(user);

        var userDto = new UserDto(
            user.Id,
            user.FullName,
            user.Email,
            user.Role,
            user.DepartmentId,
            user.IsActive,
            user.CreatedAt);

        return new AuthResponseDto(
            token.AccessToken,
            token.ExpiresAt,
            userDto);
    }
}
