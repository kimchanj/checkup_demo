using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthCheckClient.Models
{
    public class UpdateStatusResponse
    {
        public int id { get; set; }
        public string statusCode { get; set; }
        public string statusName { get; set; }
        public string message { get; set; }
    }
}
