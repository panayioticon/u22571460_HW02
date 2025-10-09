using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u22571460_HW02.Models
{

    public class PetView
    {
        public int PetID { get; set; }
        public string PetName { get; set; }
        public int Age { get; set; }
        public decimal PetWeight { get; set; }
        public string Gender { get; set; }
        public string PetDescription { get; set; }
        public string PetImage { get; set; }
        public DateTime PostDate { get; set; }
        public string StatusName { get; set; }
        public string TypeName { get; set; }
        public string BreedName { get; set; }
        public string LocationName { get; set; }
        public string PostedBy { get; set; }
        public string AdoptedBy {  get; set; }
    }


    public class PetViewModel
    {

        public List<PetType> Types { get; set; } = new List<PetType>();
        public List<Breed> Breeds { get; set; } = new List<Breed>();
        public List<PetLocation> Locations { get; set; } = new List<PetLocation>();


        public int? SelectedTypeId { get; set; }
        public int? SelectedBreedId { get; set; }
        public int? SelectedLocationId { get; set; }

        public List<PetView> Pets { get; set; } = new List<PetView>();
    }

    public class AdoptViewModel
    {
        public PetView Pet { get; set; }
        public int SelectedUserId { get; set; }
        public List<PetUser> Users { get; set; } = new List<PetUser>();

    }

    public class PostViewModel
    {
        public Pet Pet { get; set; }
        public int SelectedUserId { get; set; }
        public List<PetUser> Users { get; set; } = new List<PetUser>();

        public List<PetType> Types { get; set; }
        public List<Breed> Breeds { get; set; }
        public List<PetLocation> Locations { get; set; }
        public List<string> Genders { get; set; }

        public int? SelectedTypeId { get; set; }
        public int? SelectedBreedId { get; set; }
        public int? SelectedLocationId { get; set; }
    }
    public class DonateViewModel
    {
        public Donation Donation { get; set; }
        public int SelectedUserId { get; set; }
        public List<PetUser> Users { get; set; }
        public decimal Goal {  get; set; }
        public decimal Total {  get; set; }
        public decimal Percent { get; set; }
    }
}