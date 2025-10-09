using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u22571460_HW02.Models
{
    public class Adoption
    {
        public int AdoptionID {  get; set; }
        public int PetID {  get; set; }
        public int UserID {  get; set; }
        public DateTime AdoptionDate { get; set; }

    }
    public class Adopted
    {
        public int PetId{ get; set; }
        public string UserName{ get; set; }
    }
}