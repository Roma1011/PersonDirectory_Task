using PersonDirectory.Core.UseCase.Ports.Driven.Persistence;

namespace PersonDirectory.Infrastructure.Adapters.Driven.Persistence.EfCore;

[Scoped]
internal sealed class UnitOfWork(AppDbContext ctx): IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct = default) => ctx.SaveChangesAsync(ct);
}