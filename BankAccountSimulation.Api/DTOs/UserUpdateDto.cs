namespace BankAccountSimulation.Api.DTOs;

public class UserUpdateDto
{
    public string FullName { get; set; } = string.Empty;

    public string CardNumber { get; set; } = string.Empty;

    public decimal Balance { get; set; }
}
