using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WMS.Models
{
        public class ReturnRequest
        {
            public int OrderId { get; }
            public string CustomerName { get; }
            public DateTime RequestedAt { get; }
            public bool IsApproved { get; set; }

            public ReturnRequest(int orderId, string customerName)
            {
                OrderId = orderId;
                CustomerName = customerName;
                RequestedAt = DateTime.Now;
                IsApproved = false;
            }

            public override string ToString()
            {
                return $"Order #{OrderId} | {CustomerName} | {RequestedAt}";
            }
        }
    
}
