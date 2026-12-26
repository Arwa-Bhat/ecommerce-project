using EcommerceBusinessHub.Application.Abstraction.IRepository;
using EcommerceBusinessHub.Domain.Entities;
using EcommerceBusinessHub.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace EcommerceBusinessHub.Persistence.Repository
{
    public class BaseRepository<T>(EcommerceBusinessHubContext context):IBaseRepository<T> where T :BaseEntity, new()
    {
        public async Task<int> AddAsync(T entity)
        {
            await context.AddAsync(entity);
            return await context.SaveChangesAsync();

        }

        public async Task<int> AddRangeAsync(IEnumerable<T> entities)
        {
            await context.AddRangeAsync(entities);
            return await context.SaveChangesAsync();
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>> expression)
        {
            return await context.Set<T>().CountAsync(expression);
        }

        public async Task<int> DeleteAsync(T entity)
        {
            await Task.Run(() => context.Remove(entity));
            return await context.SaveChangesAsync();
        }

        public async Task<int> DeleteByIdAsync(Guid id)
        {
            var model = new T() { Id = id };
            await Task.Run(() => context.Remove(model));
            return await context.SaveChangesAsync();



        }

        public async Task<int> DeleteRangeAsync(IEnumerable<T> entities)
        {
            await Task.Run(() => context.RemoveRange(entities));
            return await context.SaveChangesAsync();
        }

        public async Task<int> DeleteRangeIdAsync(IEnumerable<Guid> ids)
        {
            List<T> entitiesadded = new List<T>();
            foreach (var id in ids)
            {
                var entity = new T() { Id = id };
                context.Add(entity);
            }
            await Task.Run(() => context.RemoveRange(entitiesadded));
            return await context.SaveChangesAsync();

        }

        public async Task<IQueryable<T>> FindByAsync(Expression<Func<T, bool>> expression)
        {
            return await Task.Run(() => context.Set<T>().Where(expression));
        }

        public async Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> expression)
        {
            return await context.Set<T>().FirstOrDefaultAsync(expression);
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            return await context.Set<T>().ToListAsync();
        }

        public async Task<T> GetByIdAsync(Guid id)
        {
            return await context.Set<T>().FindAsync(id);
        }

        public async Task<bool> IsExistAsync(Expression<Func<T, bool>> expression)
        {
            return await context.Set<T>().AnyAsync(expression);
        }

        public async Task<T> LastOrDefaultAsync(Expression<Func<T, bool>> expression)
        {
            return await context.Set<T>().LastOrDefaultAsync(expression);
        }

        public async Task<int> UpdateAsync(T entity)
        {
            await Task.Run(() => context.Update(entity));
            return await context.SaveChangesAsync();
        }

        public async Task<int> UpdateRangeAsync(IEnumerable<T> entities)
        {
            await Task.Run(() => context.UpdateRange(entities));
            return await context.SaveChangesAsync();
        }
    }
}
