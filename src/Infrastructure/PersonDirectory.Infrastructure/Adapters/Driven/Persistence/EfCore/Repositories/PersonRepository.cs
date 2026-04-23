using Microsoft.EntityFrameworkCore;
using PersonDirectory.Core.Domain.Entities.Person;
using PersonDirectory.Core.UseCase.DTOs;
using PersonDirectory.Core.UseCase.Ports.Driven.Persistence;

namespace PersonDirectory.Infrastructure.Adapters.Driven.Persistence.EfCore.Repositories;

[Scoped]
internal sealed class PersonRepository(AppDbContext ctx) : IPersonRepository
{
    public Task<Person?> GetByIdAsync(int id, CancellationToken ct = default)
        => ctx.Persons.FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<Person?> GetWithDetailsAsync(int id, CancellationToken ct = default)
        => ctx.Persons
            .Include(p => p.City)
            .Include(p => p.Phones)
            .Include(p => p.Relations)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<bool> ExistsByPersonalNumberAsync(string personalNumber, int? excludeId, CancellationToken ct = default)
        => ctx.Persons.AnyAsync(p => p.PersonalNumber == personalNumber && (excludeId == null || p.Id != excludeId),
            ct);

    public async Task AddAsync(Person person, CancellationToken ct = default)
        => await ctx.Persons.AddAsync(person, ct);

    public void Remove(Person person) => ctx.Persons.Remove(person);

    public async Task<PagedResult<PersonListItemDto>> SearchAsync(PersonSearchQuery q, CancellationToken ct = default)
    {
        var query = ctx.Persons.Include(p => p.City).AsQueryable();

        if (!string.IsNullOrWhiteSpace(q.Quick))
        {
            var like = $"%{q.Quick.Trim()}%";
            query = query.Where(p =>
                EF.Functions.Like(p.FirstName, like) ||
                EF.Functions.Like(p.LastName, like) ||
                EF.Functions.Like(p.PersonalNumber, like));
        }

        if (!string.IsNullOrWhiteSpace(q.FirstName))
            query = query.Where(p => EF.Functions.Like(p.FirstName, $"%{q.FirstName}%"));
        if (!string.IsNullOrWhiteSpace(q.LastName))
            query = query.Where(p => EF.Functions.Like(p.LastName, $"%{q.LastName}%"));
        if (!string.IsNullOrWhiteSpace(q.PersonalNumber))
            query = query.Where(p => EF.Functions.Like(p.PersonalNumber, $"%{q.PersonalNumber}%"));
        if (q.Gender.HasValue) query = query.Where(p => p.Gender == q.Gender);
        if (q.CityId.HasValue) query = query.Where(p => p.CityId == q.CityId);
        if (q.BirthDateFrom.HasValue) query = query.Where(p => p.BirthDate >= q.BirthDateFrom);
        if (q.BirthDateTo.HasValue) query = query.Where(p => p.BirthDate <= q.BirthDateTo);

        var page = q.Page <= 0 ? 1 : q.Page;
        var size = q.PageSize <= 0 ? 20 : Math.Min(q.PageSize, 200);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(p => p.LastName).ThenBy(p => p.FirstName)
            .Skip((page - 1) * size).Take(size)
            .Select(p => new PersonListItemDto(
                p.Id, p.FirstName, p.LastName, p.PersonalNumber, p.Gender, p.BirthDate,
                p.CityId, p.City!.Name, p.ImagePath))
            .ToListAsync(ct);

        return new PagedResult<PersonListItemDto>(items, total, page, size);
    }

    public async Task<IReadOnlyList<RelatedPersonsReportRow>> RelatedPersonsReportAsync(CancellationToken ct = default)
    {
        var rows = await ctx.Relations
            .GroupBy(r => new { r.PersonId, r.Type })
            .Select(g => new
            {
                g.Key.PersonId,
                g.Key.Type,
                Count = g.Count()
            })
            .Join(ctx.Persons,
                g => g.PersonId,
                p => p.Id,
                (g, p) => new RelatedPersonsReportRow(p.Id, p.FirstName + " " + p.LastName, g.Type, g.Count))
            .OrderBy(x => x.FullName).ThenBy(x => x.Type)
            .ToListAsync(ct);
        return rows;
    }
}