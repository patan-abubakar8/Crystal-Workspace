using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Domain.Entities;
using CrystalSpace.Infrastructure.Persistence;

namespace CrystalSpace.Infrastructure.Repositories;

/// <summary>Expense module: categories and claims.</summary>
public sealed class ExpenseRepository(ApplicationDbContext context)
    : Repository<Expense>(context), IExpenseRepository
{
    public IRepository<ExpenseCategory> Categories { get; } = new Repository<ExpenseCategory>(context);
}
