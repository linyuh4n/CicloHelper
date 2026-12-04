using CicloHelper.Application.MenstrualTracking;
using CicloHelper.Domain.MenstrualTracking;
using CicloHelper.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CicloHelper.Infrastructure.MenstrualTracking;

public sealed class MenstrualPeriodRepository : IMenstrualPeriodRepository
{
    private readonly ApplicationDbContext _context;

    public MenstrualPeriodRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MenstrualPeriod?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.MenstrualPeriods
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted, cancellationToken);
    }

    public async Task<IReadOnlyList<MenstrualPeriod>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.MenstrualPeriods
            .Where(p => p.UserId == userId && !p.IsDeleted)
            .OrderByDescending(p => p.StartDate)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(MenstrualPeriod period, CancellationToken cancellationToken = default)
    {
        _context.MenstrualPeriods.Add(period);
        await Task.CompletedTask;
    }

    public async Task UpdateAsync(MenstrualPeriod period, CancellationToken cancellationToken = default)
    {
        _context.MenstrualPeriods.Update(period);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(MenstrualPeriod period, CancellationToken cancellationToken = default)
    {
        period.SoftDelete();
        _context.MenstrualPeriods.Update(period);
        await Task.CompletedTask;
    }
}
