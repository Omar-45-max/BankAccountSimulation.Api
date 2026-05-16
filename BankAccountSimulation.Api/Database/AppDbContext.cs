using BankAccountSimulation.Api.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BankAccountSimulation.Api.Database;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }

    public DbSet<Transaction> Transactions { get; set; }
}
