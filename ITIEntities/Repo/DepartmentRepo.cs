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
    public interface IEntityRepo<T>
    {
        List<T> GetAll(string navprop = null);
        T GetById(int id);

        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
        int SaveChanges();
        List<T> FindAll(Expression<Func<T, bool>>cond); 


    }
       
    public class DepartmentRepo : IEntityRepo<Department>
    {
        ITIContext context;// = new ITIContext();
        public DepartmentRepo(ITIContext _context)
        {
            context = _context;
        }

        public void Add(Department entity)
        {
            context.Departments.Add(entity);
            //context.SaveChanges();
        }

        public void Delete(int id)
        {
            context.Departments.Remove(GetById(id));
            //context.SaveChanges();
        }

        public List<Department> FindAll(Expression<Func<Department, bool>> cond)
        {
            return context.Departments.Where(cond).ToList();
        }

        public List<Department> GetAll()
        {
            return context.Departments.ToList();
        }

        public List<Department> GetAll(string navprop = null)
        {
            throw new NotImplementedException();
        }

        public Department GetById(int id)
        {
            return context.Departments.Find(id);
        }

        public int SaveChanges()
        {
            return context.SaveChanges();
        }

        public void Update(Department entity)
        {
            context.Departments.Update(entity);
            //context.SaveChanges();
        }
    }
}
