using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Udemy.Application.Contracts;
using Udemy.Domain.Entities;
using Udemy.Infrastructure.DbContext;
using Udemy.Infrastructure.Repositories;

namespace Udemy.Infrastructure.Unitofwork
{
    //public class  UnitOfWork<TEntity>: IUnitOfWork<TEntity> where TEntity : class
    //{
    //    private readonly MyDbContext _context;
    //    private GenaricRepository<TEntity>? _repo;

    //    public UnitOfWork(MyDbContext context)
    //    {
    //        _context = context;
    //    }

    //    public GenaricRepository<TEntity> Repository
    //    {
    //        get
    //        {
    //            if (_repo == null)
    //                _repo = new GenaricRepository<TEntity>(_context);

    //            return _repo;
    //        }
    //    }

    //    public async Task<int> SaveAsync()
    //    {
    //        return await _context.SaveChangesAsync();
    //    }
    //}
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MyDbContext _context;
        private readonly Dictionary<Type, object> _repositories;

        private ISubCategoryRepo _subCategoryRepo;

        public ISubCategoryRepo SubCategoryRepo
            => _subCategoryRepo ??= new SubCategoryRepo(_context);


        public UnitOfWork(MyDbContext context)
        {
            _context = context;
            _repositories = new Dictionary<Type, object>();
        }

        public IGenaricRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity
        {
            var type = typeof(TEntity);

            if (!_repositories.ContainsKey(type))
            {
                var repo = new GenaricRepository<TEntity>(_context);
                _repositories[type] = repo;
            }

            return (IGenaricRepository<TEntity>)_repositories[type];
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }

}
