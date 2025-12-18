using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using author.Models;

namespace author.Services
{
    internal static class Helper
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
    }
}
