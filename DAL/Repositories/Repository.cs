using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

namespace FreelancePlatform.DAL.Repositories
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        protected readonly DbContext _context;
        protected readonly DbSet<TEntity> _dbSet;

        public Repository(DbContext context)
        {
            _context = context;
            _dbSet = context.Set<TEntity>();
        }

        // Базовые CRUD операции
        public virtual void Add(TEntity entity)
        {
            _dbSet.Add(entity);
        }

        public virtual void Update(TEntity entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
        }

        public virtual void Delete(TEntity entity)
        {
            Remove(entity);
        }

        public virtual void Delete(int id)
        {
            var entity = _dbSet.Find(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
            }
        }

        public virtual IEnumerable<TEntity> GetAll()
        {
            try
            {
                Console.WriteLine($"📋 Repository.GetAll() для {typeof(TEntity).Name}");
                var result = _dbSet.ToList();
                Console.WriteLine($"✅ GetAll: найдено {result.Count} записей");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка в GetAll: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"❌ Inner: {ex.InnerException.Message}");
                }
                throw;
            }
        }

        public virtual TEntity Get(int id)
        {
            return _dbSet.Find(id);
        }

        public virtual IEnumerable<TEntity> Find(Expression<Func<TEntity, bool>> predicate)
        {
            try
            {
                Console.WriteLine($"🔍 Repository.Find() для {typeof(TEntity).Name}");
                Console.WriteLine($"🔍 Выражение: {predicate}");

                var allItems = _dbSet.ToList();
                Console.WriteLine($"🔍 Всего записей в таблице: {allItems.Count}");

                var query = _dbSet.Where(predicate);
                Console.WriteLine($"🔍 Query создан успешно");

                var result = query.ToList();
                Console.WriteLine($"✅ Find: найдено {result.Count} записей");

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка в Find: {ex.Message}");
                Console.WriteLine($"❌ Тип ошибки: {ex.GetType().FullName}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine($"❌ Inner Exception: {ex.InnerException.Message}");
                    Console.WriteLine($"❌ Inner Type: {ex.InnerException.GetType().FullName}");

                    if (ex.InnerException.InnerException != null)
                    {
                        Console.WriteLine($"❌ Inner-Inner: {ex.InnerException.InnerException.Message}");
                    }
                }

                Console.WriteLine($"❌ StackTrace:");
                Console.WriteLine(ex.StackTrace);

                throw;
            }
        }

        public virtual TEntity SingleOrDefault(Expression<Func<TEntity, bool>> predicate)
        {
            return _dbSet.SingleOrDefault(predicate);
        }

        public virtual void AddRange(IEnumerable<TEntity> entities)
        {
            _dbSet.AddRange(entities);
        }

        public virtual void Remove(TEntity entity)
        {
            _dbSet.Remove(entity);
        }

        public virtual void RemoveRange(IEnumerable<TEntity> entities)
        {
            _dbSet.RemoveRange(entities);
        }

        public virtual int Count()
        {
            return _dbSet.Count();
        }

        public virtual int Count(Expression<Func<TEntity, bool>> predicate)
        {
            return _dbSet.Count(predicate);
        }

        public virtual bool Any(Expression<Func<TEntity, bool>> predicate)
        {
            return _dbSet.Any(predicate);
        }
    }
}