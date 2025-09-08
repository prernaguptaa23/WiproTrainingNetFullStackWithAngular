using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repos.Repos
{
    public interface IRepogeneric<T> where T : class
    {
        IEnumerable<T> GetAll();

        T GetById(int? id);

        string Create(T obj);

        string Delete(T obj);

        string Update(T obj);

    }

    public class repogeneric<T> : IRepogeneric<T> where T : class
    {
        private DbSet<T> db = null;
        private readonly RepoContext _context;

        public repogeneric(RepoContext context)
        {
            _context = context;
            db = _context.Set<T>();
        }

        public string Create(T Obj)
        {
            try
            {
                _context.Add<Obj>;
                _context.SaveChanges();
                return "Successfu; addition of record"
            }
            catch (Exception ex)
            {
                return "Failed with error " + ex.StackTrace;
            }
        }

        public IEnumerable<T> GetAll()
        {
            return db.ToList();
        }

        public T GetById(int? id)
        {
            return db.Find();

        }

        string IRepogeneric<T>.Create(T obj)
        {
            throw new NotImplementedException();
        }

        public string Delete(T obj)
        {
            throw new NotImplementedException();
        }

        public string Update(T obj)
        {
            throw new NotImplementedException();
        }
    }
}
