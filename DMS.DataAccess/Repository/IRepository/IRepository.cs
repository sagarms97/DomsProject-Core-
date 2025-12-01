using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DMS.DataAccess.Repository.IRepository
{
    public interface IRepository<T> where T : class
    {
        //This folder contains interfaces — like blueprints or contracts — that define what actions are available.

       // IEnumerable<T> GetAll(string? includeProperties = null);  

        IEnumerable<T> GetAll(Expression<Func<T, bool>>? filter = null, string? includeProperties = null);

        T Get(Expression<Func<T, bool>> filter, string? includeProperties = null, bool tracked = false);
        //just think  of this is as ->  _db.Categories.FirstOrDefault(u => u.Id==id);

        void Add(T entity);

        // void Update(T entity); we dont need this, we call this in separate repository called UnityOfWork

        void Remove(T entity);

        void RemoveRange(IEnumerable<T> entity);
    }
}
