using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Valov_PR23101_HashPassword.Models;

namespace Valov_PR23101_HashPassword
{
    public static class Helper
    {
        private static MineralsEntities _context;
        public static MineralsEntities GetContext()
        {
            if (_context == null)
            {
                _context = new MineralsEntities();
            }
            return _context;
        }
        public static void CreateEmployee(Employees employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
        } 

    }
}
