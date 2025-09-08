using Microsoft.EntityFrameworkCore;
using Models;
using Repos.Repos;
using System;
using System.Collections.Generic;

namespace Repos
{
    
    public class Dept : IDept
    {
        private readonly RepoContext _context;

        public Dept(RepoContext context)
        {
            _context = context;
        }

        public string AddDept(Department dept)
        {
            try
            {
                _context.Departments.Add(dept);
                _context.SaveChanges();
                return $" Successful addition of department!";
            }
            catch (Exception ex)
            {
                return "Department Addition failed with error: " + ex.Message;
            }
        }

        public string EditDept(Department dept)
        {
            throw new NotImplementedException();
        }

        public List<Department> GetDepartment()
        {
            return _context.Departments.ToList();
        }

        public string RemoveDept(int id)
        {
            _context.Remove(_context.Departments.Find(id));
            return "Success";
        }
    }
}
