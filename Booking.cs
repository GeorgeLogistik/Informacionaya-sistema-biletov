using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    public class Booking
    {
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public int TourId { get; set; }
        public string BookingDate { get; set; }
        public int PeopleCount { get; set; }
        public double TotalPrice { get; set; }
        public string Status { get; set; }
        public string TourTitle { get; set; }
        public string ClientName { get; set; }
    }
}
