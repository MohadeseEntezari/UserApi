using UserApplication.Common;
using UserApplication.User.Dtos;
using UserApplication.User.interfaces;
using UserDomain;
using UserDomain.Repositories;

namespace UserApplication.User.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IEmailSender _emailSender;
    public UserService(IUserRepository userRepository, IEmailSender emailSender)
    {
        _userRepository = userRepository;
        _emailSender = emailSender;
    }
    public async Task<Guid> CreateUserAsync(CreateUserDto dto)
    {
        var user = new UserDomain.User(dto.FirstName, dto.LastName, dto.Email);
        await _userRepository.AddAsync(user);

        await _emailSender.SendAsync(dto.Email, "User Application", $"Dear {dto.FirstName} {dto.LastName} welcome to our sites!!!");
        return user.Id;
    }

    public async Task<UserDto> GetUserAsync(Guid id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user is null)
            return null;

        return new UserDto
        {
            Id = id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            CreatedAt = user.CreatedAt,
        };
    }
}
