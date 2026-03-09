using ITIEntities.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ITIEntities.Repo
{
    public class EntityRepo<T>:IEntityRepo<T> where T : class
    {
        ITIContext context;
        DbSet<T> set;
        public EntityRepo(ITIContext _contxt)
        {
            context = _contxt;
            set=context.Set<T>();//this is a function that returns the set we are working with but iy must come with the sentence where T : class
        }
        public List<T> FindAll(Expression<Func<T, bool>> cond)
        {
            return set.Where(cond).ToList();
        }
        public List<T> GetAll(string navprop = null)
        {
            if (navprop == null)
                return set.ToList();
            return set.Include(navprop).ToList();
        }
        public T GetById(int id)
        {
            return set.Find(id);
        }

        public void Add(T student)
        {
            set.Add(student);
            context.SaveChanges();
        }
        public void Update(T student)
        {
            set.Update(student);
            context.SaveChanges();
        }
        public void Delete(int id)
        {
            set.Remove(GetById(id));
            context.SaveChanges();
        }

        public int SaveChanges()
        {
            return context.SaveChanges();
        }
    }
}
