using BankAccountSimulation.Api.DTOs;

namespace BankAccountSimulation.Api.Interfaces;

public interface ITransactionService
{
    Task<List<TransactionGetDto>> GetAllAsync();

    Task<TransactionGetDto?> GetByIdAsync(int id);

    Task CreateAsync(TransactionCreateDto dto);

    Task DeleteAsync(int id);
}