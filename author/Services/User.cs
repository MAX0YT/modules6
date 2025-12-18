using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using author.Models;

namespace author.Services
{
    internal class User
    {
        public string FIO { get; set; }
        public string Position { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Department { get; set; }
        public Employees Employee { get; set; }
        public User() { }
    }
}
