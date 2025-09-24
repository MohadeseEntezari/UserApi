using UserApplication.User.Dtos;

namespace UserApplication.User.interfaces;

public interface IUserService
{
    Task<Guid> CreateUserAsync(CreateUserDto dto);
    Task<UserDto> GetUserAsync(Guid id);

}
