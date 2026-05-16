using BankAccountSimulation.Api.DTOs;

namespace BankAccountSimulation.Api.Interfaces;

public interface IUserService
{
    Task<List<UserGetDto>> GetAllAsync();

    Task<UserGetDto?> GetByIdAsync(int id);

    Task CreateAsync(UserCreateDto dto);

    Task UpdateAsync(int id, UserUpdateDto dto);

    Task DeleteAsync(int id);
}