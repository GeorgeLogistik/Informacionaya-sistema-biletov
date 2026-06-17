using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    public class Tour
    {
        public int TourId { get; set; }
        public string Title { get; set; }
        public string Country { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public string DateStart { get; set; }
        public string DateEnd { get; set; }
        public string Hotel { get; set; }
        public int SeatsTotal { get; set; }
        public int SeatsLeft { get; set; }
    }
}
