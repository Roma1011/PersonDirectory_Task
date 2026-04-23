namespace PersonDirectory.Core.UseCase.Ports.Driven.Persistence;

[Scoped]
internal interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
