using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthCheckClient.Models
{
    public class CheckupItemDto
    {
        public int Id { get; set; }
        public string ReservationNo { get; set; }
        public string PatientName { get; set; }
        public string BirthDate { get; set; }
        public string PhoneNo { get; set; }
        public string ReservationDate { get; set; }
        public string ExamType { get; set; }
        public string StatusCode { get; set; }
        public string StatusName { get; set; }
        public string DoctorName { get; set; }
    }
}
