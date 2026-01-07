using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WMS.Helpers.Exceptions
{
public class OutOfStockException : Exception
    {
        public OutOfStockException(string m) : base("the required quantity is not available") { }
    }
}
