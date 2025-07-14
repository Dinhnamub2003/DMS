using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Project.Business.Infrastructure
{
    public class BaseRepository<T, TC> : IBaseRepository<T>
     where T : class
     where TC : DbContext
    {


        protected readonly TC dataContext;
        protected readonly DbSet<T> dbset;


        public BaseRepository(TC dbContext)
        {
            dataContext = dbContext;
            dbset = dbContext.Set<T>();
        }


        public void Add(T entity)
        {
            dbset.Add(entity);
        }


        public void AddRange(IEnumerable<T> entities)
        {
            dbset.AddRange(entities);

        }


        public virtual void Delete(T entity, bool isHardDelete = false)
        {
            dbset.Remove(entity);
            dataContext.Entry(entity).State = EntityState.Deleted;
        }


        public virtual void Delete(Expression<Func<T, bool>> where, bool isHardDelete = false)
        {
            var entities = GetQuery(where).AsEnumerable();
            foreach (var entity in entities)
            {
                Delete(entity, isHardDelete);
            }
        }



        public void Delete(int id)
        {
            var entity = dbset.Find(id);
            if (entity != null)
            {
                dbset.Remove(entity);
            }
        }


        public virtual T GetById(int Id)
        {
            return dbset.Find(Id);
        }


        public IQueryable<T> GetQuery()
        {
            return dbset.AsQueryable();
        }


        public IQueryable<T> GetQuery(Expression<Func<T, bool>> where)
        {
            return GetQuery().Where(where);
        }


        public virtual void Update(T entity)
        {
            dataContext.Entry(entity).State = EntityState.Modified;
        }


        public void Update(List<T> entity)
        {
            entity.ForEach(a => Update(a));
        }

        public void UpdateRange(IEnumerable<T> entities)
        {
            foreach (var entity in entities)
            {
                dbset.Update(entity);  // Entity Framework will track these entities for changes.
            }
        }



        public async Task<T?> GetByIdAsync(int id)
        {
            return await dbset.FindAsync(id);  // Already async method.
        }

        public async Task<IQueryable<T>> GetQueryAsync()
        {
            return await Task.FromResult(dbset.AsQueryable()); // Wrapping the query for async.
        }


        public void DeleteRange(IEnumerable<T> entities, bool isHardDelete = false)
        {
            dbset.RemoveRange(entities);
            foreach (var entity in entities)
            {
                dataContext.Entry(entity).State = EntityState.Deleted;
            }
            dataContext.SaveChanges();
        }
    }
}
