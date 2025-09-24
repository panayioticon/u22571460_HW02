using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u22571460_HW02.Models
{
    public class Pet
    {
        public int PetID { get; set; }
        public string PetName { get; set; }
        public int Age { get; set; }
        public decimal PetWeight { get; set; }
        public string Gender {  get; set; }
        public string PetDescription {  get; set; }
        public string PetImage {  get; set; }
        public DateTime PostDate { get; set; }
        public int StatusID { get; set; }
        public int PetTypeID { get; set; }
        public int BreedID { get; set; }
        public int LocationID { get; set; }
        public int UserID { get; set; }
    }
}