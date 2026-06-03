using Cashflow.Models.DTO;

namespace Cashflow.Models.Contract;

public abstract class UserServiceContract
{
    public abstract Task<UserResponseDTO> CreateUser(UserCreateDTO userDTO);

    public abstract Task<UserResponseDTO> GetUserById(int id);

    public abstract Task<List<UserResponseDTO>> GetAllUsers();

    public abstract Task<UserResponseDTO> UpdateUser(int id, UserCreateDTO userDTO);

    public abstract Task DeleteUserById(int id);
}