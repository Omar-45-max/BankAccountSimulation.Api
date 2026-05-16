namespace BankAccountSimulation.Api.DTOs;

public class TransactionGetDto
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string TransactionType { get; set; } = string.Empty;

    public DateTime TransactionDate { get; set; }
}