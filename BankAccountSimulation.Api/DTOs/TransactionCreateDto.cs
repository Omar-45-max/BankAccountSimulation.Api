namespace BankAccountSimulation.Api.DTOs;

public class TransactionCreateDto
{
    public int UserId { get; set; }

    public decimal Amount { get; set; }

    public string TransactionType { get; set; } = string.Empty;
}
