using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u22571460_HW02.Models
{
    public class Donation
    {
        public int DonationID {  get; set; }
        public int UserID {  get; set; }
        public Decimal Amount {  get; set; }
        public DateTime DonationDate { get; set; }
    }
}