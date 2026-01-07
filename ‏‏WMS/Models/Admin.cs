
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WMS.Models
{
   public sealed class Admin:User
    {
        public Admin()
        {
            Role = "Admin";
        }
    }
}
