using CicloHelper.Domain.MenstrualTracking;

namespace CicloHelper.Application.MenstrualTracking;

public interface IMenstrualPeriodRepository
{
    Task<MenstrualPeriod?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MenstrualPeriod>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task AddAsync(MenstrualPeriod period, CancellationToken cancellationToken = default);
    Task UpdateAsync(MenstrualPeriod period, CancellationToken cancellationToken = default);
    Task DeleteAsync(MenstrualPeriod period, CancellationToken cancellationToken = default);
}
