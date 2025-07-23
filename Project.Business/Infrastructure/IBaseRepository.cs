using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Project.Business.Infrastructure
{
    public interface IBaseRepository<T> where T : class
    {
        void Add(T entity);
        void AddRange(IEnumerable<T> entities);
        void Update(T entity);
        void Update(List<T> entity);
        void Delete(T entity, bool isHardDelete = false);
        void Delete(int id);
        void Delete(Expression<Func<T, bool>> where, bool isHardDelete = false);

        void DeleteRange(IEnumerable<T> entities, bool isHardDelete = false);  // New method
        void UpdateRange(IEnumerable<T> entities);
        IQueryable<T> GetQuery();
        Task<IQueryable<T>> GetQueryAsync();
        IQueryable<T> GetQuery(Expression<Func<T, bool>> where);
        T GetById(int Id);
        Task<T?> GetByIdAsync(int id);





    }
}
