using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WMS.Helpers.Interfaces
{
    public interface IPayment
    {
        bool Pay(double amount);
    }
}
