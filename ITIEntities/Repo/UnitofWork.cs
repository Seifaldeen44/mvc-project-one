using ITIEntities.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITIEntities.Repo
{
    public interface IUnitofWork 
    {
        public EntityRepo<Department> DeptRepo { get; }
        public EntityRepo<Student> StudentRepo { get; }
        int SaveChanges();
    }
    public class UnitofWork:IUnitofWork
    {
        ITIContext context;
        public EntityRepo<Department> DeptRepo { get; }
        public EntityRepo<Student> StudentRepo { get; }

        public UnitofWork(ITIContext _context)
        {
            context = _context;
            DeptRepo = new EntityRepo<Department>(context);
            StudentRepo = new EntityRepo<Student>(context);
        }

        public int SaveChanges()
        {
            return context.SaveChanges();   
        }
    }
}
