using Demo.DAL.Data;
using Demo.DAL.Models;
using Drmo.BLL.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drmo.BLL.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private protected readonly AppDbContext _context;


        public GenericRepository(AppDbContext context) // Ask CLR Create Object From AppDbContext
        {
            // _context = new AppDbContext();
            _context = context;
        }

        public void Add(T entity)
        {
            if (entity is not null)
            {
                //_context.Employees.Add(entity);
                _context.Add(entity);
                //return _context.SaveChanges();
            }
            //return -1;
        }

        public void Delete(T entity)
        {
            if (entity is not null)
            {
                //_context.Employees.Remove(entity);
                _context.Remove(entity);
                //return _context.SaveChanges();
            }
            //return 0;
        }

        public async Task<T> Get(int id)
        {
            //var employees = _context.Employees.FirstOrDefault(D => D.Id == id);
            var Result = await _context.Set<T>().FindAsync(id);
            return Result;
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            //var employees = _context.Employees.ToList();
            //var employees = _context.Set<Employee>.ToList();
            if(typeof(T) == typeof(Employee))
            {
                return (IEnumerable<T>) await  _context.Employees.Include(E => E.Department).ToListAsync();
            }
            else
            {
                return await _context.Set<T>().ToListAsync();
            }
            
        }

        public void Update(T entity)
        {
            //_context.Employees.Remove(entity);
            _context.Update(entity);
            //return _context.SaveChanges();
        }

        //T IEmployeeRepository.Get(int id)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
