using System.Linq.Expressions;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Chipsoft.Assignments.EPDConsole.Infrastructure.DataAccess.Repositories;

    public class Repository<TModel> : IRepository<TModel> where TModel : class
    {
        protected DbContext DbContext { get; }
        protected DbSet<TModel> DbSet { get; }

        protected Repository(DbContext dbContext, DbSet<TModel> dbSet)
        {
            DbContext = dbContext;
            DbSet = dbSet;
        }

        public async Task<IList<TModel>> GetAll(CancellationToken cancellationToken = default)
        {
            return await DbSet.ToListAsync(cancellationToken: cancellationToken);
        }

        public async Task<IList<TModel>> Find(Expression<Func<TModel, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            return await DbSet.Where(predicate).ToListAsync(cancellationToken: cancellationToken);
        }

        public async Task<TModel?> FindById(object id, CancellationToken cancellationToken = default)
        {
            return await DbSet.FindAsync(new[] { id }, cancellationToken);
        }

        public async Task<TModel?> Single(Expression<Func<TModel, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            return await DbSet.SingleOrDefaultAsync(predicate, cancellationToken);
        }

        public async Task<TModel> Create(TModel toCreate, CancellationToken cancellationToken = default)
        {
            await DbSet.AddAsync(toCreate, cancellationToken);
            await DbContext.SaveChangesAsync(cancellationToken);
            return toCreate;
        }


        public async Task Update(TModel toUpdate, CancellationToken cancellationToken = default)
        {
            DbSet.Update(toUpdate);
            await DbContext.SaveChangesAsync(cancellationToken);
        }


        public async Task Delete(TModel toDelete, CancellationToken cancellationToken = default)
        {
            DbSet.Remove(toDelete);
            await DbContext.SaveChangesAsync(cancellationToken);
        }
    }