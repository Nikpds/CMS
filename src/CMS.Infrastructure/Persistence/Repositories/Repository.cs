using CMS.Domain.Entities;
using CMS.Domain.Interfaces;
using CMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CMS.Infrastructure.Persistence.Repositories;

public class Repository<T> : IRepository<T> where T : BaseEntity
{
	protected readonly CmsDbContext Context;

	public Repository(CmsDbContext context)
	{
		Context = context;
	}

	public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
		await Context.Set<T>().FindAsync([id], cancellationToken);

	public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default) =>
		await Context.Set<T>().ToListAsync(cancellationToken);

	public async Task AddAsync(T entity, CancellationToken cancellationToken = default) =>
		await Context.Set<T>().AddAsync(entity, cancellationToken);

	public void Update(T entity) => Context.Set<T>().Update(entity);

	public void Remove(T entity) => Context.Set<T>().Remove(entity);
}
