using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WMS.Helpers.Exceptions
{
  public class UnauthorizedActionException:Exception
    {
        public UnauthorizedActionException() : base("you do not have permissions") { }
    }
}
