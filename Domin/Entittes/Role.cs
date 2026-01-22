using Domin.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domin.Entittes
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public SystemRole Code { get; set; }
        public ICollection<User> Users { get; set; }
    }
}
