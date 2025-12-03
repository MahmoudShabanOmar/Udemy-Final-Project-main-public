using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Udemy.Application.Contracts;
using Udemy.Domain.Entities;
using Udemy.Infrastructure.DbContext;

namespace Udemy.Infrastructure.Repositories
{
    public class GenaricRepository<TEntity> : IGenaricRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly MyDbContext _context;
        private readonly DbSet<TEntity> _dbSet;

        public GenaricRepository(MyDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<TEntity>();

        }

        public async Task<TEntity> Create(TEntity entity)
        {
            return (await _dbSet.AddAsync(entity)).Entity;
        }

        public async Task<TEntity> Delete(int id)
        {
            var item = await _dbSet.FindAsync(id);
            if (item == null)
                return null;

            item.IsDeleted= true;
            _context.Update(item);
            return item;
        }
        public IQueryable<TEntity> GetAll()
        {
            return _dbSet;
        }

        public async Task<TEntity?> GetById(int id)
        {
     
            return await _dbSet.FindAsync(id);
        }
                                               
        public TEntity Update(TEntity entity)
        {
            return _dbSet.Update(entity).Entity;
        }
    }
}
