using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WMS.Models
{
    public class Alerts
    {
        public int Id { get; set; }
        public string message { get; set; }
        public DateTime CreatedAt { get; set; }
        public override string ToString()
        {
            return $"{CreatedAt:yyyy-MM-dd HH:mm} |{message}";
        }

    }
}
