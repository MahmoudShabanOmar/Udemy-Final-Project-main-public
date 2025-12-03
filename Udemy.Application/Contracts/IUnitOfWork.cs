using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Udemy.Domain.Entities;

namespace Udemy.Application.Contracts
{
    public interface IUnitOfWork:IDisposable
    {
        IGenaricRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity;
        ISubCategoryRepo SubCategoryRepo { get; }
        Task<int> SaveAsync();
    }
}
