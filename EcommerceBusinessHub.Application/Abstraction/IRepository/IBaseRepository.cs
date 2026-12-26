using EcommerceBusinessHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace EcommerceBusinessHub.Application.Abstraction.IRepository
{
    public interface IBaseRepository<T> where T:BaseEntity,new()
    {
        Task<IEnumerable<T>> GetAll();
        Task<T> GetByIdAsync(Guid id);
        Task<IQueryable<T>> FindByAsync(Expression<Func<T, bool>> expression);
        Task<int> CountAsync(Expression<Func<T, bool>> expression);
        Task<bool> IsExistAsync(Expression<Func<T, bool>> expression);
        Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> expression);
        Task<T> LastOrDefaultAsync(Expression<Func<T, bool>> expression);


        Task<int> AddAsync(T entity);
        Task<int> AddRangeAsync(IEnumerable<T> entities);

        Task<int> UpdateAsync(T entity);
        Task<int> UpdateRangeAsync(IEnumerable<T> entities);

        Task<int> DeleteAsync(T entity);
        Task<int> DeleteRangeAsync(IEnumerable<T> entities);
        Task<int> DeleteByIdAsync(Guid id);
        Task<int> DeleteRangeIdAsync(IEnumerable<Guid> ids);
    }
}
