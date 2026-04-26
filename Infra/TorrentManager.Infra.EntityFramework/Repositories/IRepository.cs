using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorrentManager.Infra.EntityFramework.Repositories
{
    public interface IRepository<T> where T : class
    {
        T GetById(Guid id);
        void Add(T entity);
        void Update(T entity);
        void Remove(T entity);
        IQueryable<T> Query();
        void BeginTransaction();
        void CommitTransaction();
        void RollbackTransaction();
    }
}
