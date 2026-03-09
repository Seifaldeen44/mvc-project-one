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
    public interface IStudentRepo
    {
        List<Student> GetAll(string navprop = null);
        Student GetById(int id);

        void Add(Student student);
        void Update(Student student);
        void Delete(int id);

    }
    public class StudentRepo:IEntityRepo<Student>
    {
        //ITIContext context = new ITIContext();
        ITIContext context;//= new ITIContext(); whatif you have more than context one with sql server one with mongo what can you do? of course (dependency injection)
        public StudentRepo(ITIContext _contxt)
        {
            context = _contxt;
        }
        public List<Student> FindAll(Expression<Func<Student,bool>> cond) 
        {
           return context.Students.Where(cond).ToList();
        }
        public List<Student> GetAll() {
            return context.Students.Include(s=>s.Department).ToList();//here include called eager loop as the linq act as a sql statement that join student and department and get the results back
        }
        public Student GetById(int id)
        {
            //return context.Students.SingleOrDefault(s => s.Id == id);//or just use find this method SingleOrDefault selects the top 2 from the data base if they matches it returns error 
            return context.Students.Find(id);
        }

        public void Add(Student student) { 
            context.Students.Add(student);
            //context.SaveChanges();
        }
        public void Update(Student student)
        {
            context.Students.Update(student);
           // context.SaveChanges();
        }
        public void Delete(int id)
        {
            context.Students.Remove(GetById(id));
            //context.SaveChanges();
        }

        public List<Student> GetAll(string navprop = null)
        {
            throw new NotImplementedException();
        }

        public int SaveChanges()
        {
            return context.SaveChanges();
        }
    }
}
