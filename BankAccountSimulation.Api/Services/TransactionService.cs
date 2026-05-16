// Services/TransactionService.cs

using BankAccountSimulation.Api.DTOs;
using BankAccountSimulation.Api.Entities;
using BankAccountSimulation.Api.Interfaces;

namespace BankAccountSimulation.Api.Services;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IUserRepository _userRepository;

    public TransactionService(
        ITransactionRepository transactionRepository,
        IUserRepository userRepository)
    {
        _transactionRepository = transactionRepository;
        _userRepository = userRepository;
    }

    public async Task<List<TransactionGetDto>> GetAllAsync()
    {
        var transactions = await _transactionRepository.GetAllAsync();

        return transactions.Select(x => new TransactionGetDto
        {
            Id = x.Id,
            UserId = x.UserId,
            UserName = x.UserName,
            Amount = x.Amount,
            TransactionType = x.TransactionType,
            TransactionDate = x.TransactionDate
        }).ToList();
    }

    public async Task<TransactionGetDto?> GetByIdAsync(int id)
    {
        var transaction = await _transactionRepository.GetByIdAsync(id);

        if (transaction == null)
            return null;

        return new TransactionGetDto
        {
            Id = transaction.Id,
            UserId = transaction.UserId,
            UserName = transaction.UserName,
            Amount = transaction.Amount,
            TransactionType = transaction.TransactionType,
            TransactionDate = transaction.TransactionDate
        };
    }

    public async Task CreateAsync(TransactionCreateDto dto)
    {
        var user = await _userRepository.GetByIdAsync(dto.UserId);

        if (user == null)
            return;

        if (dto.TransactionType == "Deposit")
        {
            user.Balance = user.Balance + dto.Amount;
        }
        else if (dto.TransactionType == "Withdraw")
        {
            user.Balance = user.Balance - dto.Amount;
        }

        var transaction = new Transaction
        {
            UserId = user.Id,
            UserName = user.FullName,
            Amount = dto.Amount,
            TransactionType = dto.TransactionType,
            TransactionDate = DateTime.Now
        };

        await _userRepository.UpdateAsync(user);
        await _transactionRepository.AddAsync(transaction);
    }

    public async Task DeleteAsync(int id)
    {
        var transaction = await _transactionRepository.GetByIdAsync(id);

        if (transaction == null)
            return;

        await _transactionRepository.DeleteAsync(transaction);
    }
}