using BankAccountSimulation.Api.DTOs;
using BankAccountSimulation.Api.Entities;
using BankAccountSimulation.Api.Interfaces;

namespace BankAccountSimulation.Api.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<UserGetDto>> GetAllAsync()
    {
        var users = await _repository.GetAllAsync();

        return users.Select(x => new UserGetDto
        {
            Id = x.Id,
            FullName = x.FullName,
            CardNumber = x.CardNumber,
            Balance = x.Balance
        }).ToList();
    }

    public async Task<UserGetDto?> GetByIdAsync(int id)
    {
        var user = await _repository.GetByIdAsync(id);

        if (user == null)
            return null;

        return new UserGetDto
        {
            Id = user.Id,
            FullName = user.FullName,
            CardNumber = user.CardNumber,
            Balance = user.Balance
        };
    }

    public async Task CreateAsync(UserCreateDto dto)
    {
        var user = new User
        {
            FullName = dto.FullName,
            CardNumber = dto.CardNumber,
            Balance = dto.Balance
        };

        await _repository.AddAsync(user);
    }

    public async Task UpdateAsync(int id, UserUpdateDto dto)
    {
        var user = await _repository.GetByIdAsync(id);

        if (user == null)
            return;

        user.FullName = dto.FullName;
        user.CardNumber = dto.CardNumber;
        user.Balance = dto.Balance;

        await _repository.UpdateAsync(user);
    }

    public async Task DeleteAsync(int id)
    {
        var user = await _repository.GetByIdAsync(id);

        if (user == null)
            return;

        await _repository.DeleteAsync(user);
    }
}