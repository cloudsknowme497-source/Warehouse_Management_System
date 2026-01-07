using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WMS.Helpers.Interfaces;

namespace WMS.Logics
{
    public class PaymentLogic : IPayment
    {
        public bool Pay(double amount)
        {
            return true;
        }
    }
}
