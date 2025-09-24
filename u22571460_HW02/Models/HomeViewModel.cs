using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u22571460_HW02.Models
{
    public class AdoptionRow
    {
        public string PetName { get; set; }
        public string UserName { get; set; }
        public DateTime AdoptionDate { get; set; }
    }

    public class HomeViewModel
    {
        public int AdoptedCount { get; set; }
        public List<AdoptionRow> RecentAdoptions { get; set; }
    }

}