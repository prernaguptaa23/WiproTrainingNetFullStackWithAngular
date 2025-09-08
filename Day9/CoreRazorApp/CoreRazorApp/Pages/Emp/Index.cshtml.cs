using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CoreRazorApp.Models;

namespace CoreRazorApp.Pages.Emp
{
    public class IndexModel : PageModel
    {
        private readonly CoreRazorApp.Models.OrgContext _context;

        public IndexModel(CoreRazorApp.Models.OrgContext context)
        {
            _context = context;
        }

        public IList<Employee> Employee { get;set; } = default!;

        public async Task OnGetAsync()
        {
            int id = 3;
            Employee = await _context.Employees.FromSqlRaw("spEmpList {0}",id).ToListAsync();
        }
    }
}
