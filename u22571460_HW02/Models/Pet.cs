using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;

namespace u22571460_HW02.Models
{
    public class Pet
    {
        public int PetID { get; set; }
        public string PetName { get; set; }
        public string Age { get; set; }
        public double Weight { get; set; }
        public string Gender {  get; set; }
        public string Description {  get; set; }
        public string Image {  get; set; }
        public string StatusID { get; set; }
        public int PetTypeID { get; set; }
        public int BreedID { get; set; }
        public int LocationID { get; set; }
        public int UserID { get; set; }
    }
}