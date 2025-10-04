using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Web.UI;
using System.Xml.Linq;
using u22571460_HW02.Models;

namespace u22571460_HW02.Controllers
{
    public class HomeController : Controller
    {
        string connStr = ConfigurationManager.ConnectionStrings["RescuePetConn"].ConnectionString;
        public ActionResult Index()
        {

            
            int count = 0;
            using (var con = new SqlConnection(connStr)) 
            using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Adoption", con))
            {
                con.Open();
                count = (int)cmd.ExecuteScalar();
            }
            ViewBag.AdoptedCount = count;

            var rows = new List<AdoptionRow>();
            string query = @"SELECT TOP(@EIGHT) (u.FirstName + ' ' + u.LastName) AS FullName,
            p.PetName, a.AdoptionDate FROM Adoption a INNER JOIN PetUser u ON a.UserID = u.UserID
            INNER JOIN Pet p ON a.PetID = p.PetID ORDER BY a.AdoptionDate DESC";

            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@EIGHT", System.Data.SqlDbType.Int).Value = 8;
                con.Open();
                using(var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        rows.Add(new AdoptionRow {
                            UserName = rdr["FullName"].ToString(),
                            PetName = rdr["PetName"].ToString(),
                            AdoptionDate = Convert.ToDateTime(rdr["AdoptionDate"])
                        });

                    }
                }
            }

            var viewModel = new HomeViewModel
            {
                AdoptedCount = count,
                RecentAdoptions = rows

            };

            return View(viewModel);



        }

        public ActionResult Pets(PetViewModel vm, bool? search)
        {


            vm.Types = LoadTypes();
            vm.Locations = LoadLocations();
            vm.Breeds = LoadBreeds(vm.SelectedTypeId);

            if (search == true)
            {
                vm.Pets = LoadPets(vm.SelectedTypeId, vm.SelectedBreedId, vm.SelectedLocationId);
            }
            return View(vm);
        }

        private List<PetType> LoadTypes()
        {
            var list = new List<PetType>();
            using(var con = new SqlConnection(connStr))
            using(var cmd = new SqlCommand("SELECT PetTypeID, TypeName FROM PetType ORDER BY TypeName", con))
            {
                con.Open();
                using(var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new PetType
                        {
                            PetTypeID = (int)reader["PetTypeID"],
                            TypeName = reader["TypeName"].ToString()
                        });
                    }
                }
            }
            return list;
        }
        private List<PetLocation> LoadLocations()
        {
            var list = new List<PetLocation>();
            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("SELECT LocationID, LocationName FROM PetLocation ORDER BY LocationName", con))
            {
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new PetLocation
                        {
                            LocationID = (int)reader["LocationID"],
                            LocationName = reader["LocationName"].ToString()
                        });
                    }
                }
            }
            return list;
        }
        private List<Breed> LoadBreeds(int? typeId)
        {
            var list = new List<Breed>();
            string sql = "SELECT BreedID, BreedName, PetTypeID FROM Breed ";
            if (typeId.HasValue) sql += "WHERE PetTypeID = @TypeId ORDER BY BreedName";
            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                if (typeId.HasValue) cmd.Parameters.Add("@TypeId", System.Data.SqlDbType.Int).Value = typeId.Value;
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Breed
                        {
                           BreedID= (int)reader["BreedID"],
                           BreedName = reader["BreedName"].ToString(),
                           PetTypeID = (int)reader["PetTypeID"]
                        });
                    }
                }
            }
            return list;
        }
        private List<PetView> LoadPets(int? typeId, int? breedId, int? locationId)
        {
            var list = new List<PetView>();
            string sql = @"
SELECT p.PetID, p.PetName, p.Age, p.PetWeight, p.Gender, p.PetDescription, p.PetImage, p.PostDate,
       s.StatusName, t.TypeName, b.BreedName, l.LocationName,
       (u.FirstName + ' ' + u.LastName) AS PostedBy
FROM   Pet p
JOIN   PetStatus   s ON p.StatusID   = s.StatusID
JOIN   PetType     t ON p.PetTypeID  = t.PetTypeID
JOIN   Breed       b ON p.BreedID    = b.BreedID
JOIN   PetLocation l ON p.LocationID = l.LocationID
JOIN   PetUser     u ON p.UserID     = u.UserID
  AND (@TypeId     IS NULL OR p.PetTypeID  = @TypeId)
  AND (@BreedId    IS NULL OR p.BreedID    = @BreedId)
  AND (@LocationId IS NULL OR p.LocationID = @LocationId)
ORDER BY p.PostDate DESC, p.PetName;";

            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@TypeId", System.Data.SqlDbType.Int).Value = (object)typeId ?? DBNull.Value;
                cmd.Parameters.Add("@BreedId", System.Data.SqlDbType.Int).Value = (object)breedId ?? DBNull.Value;
                cmd.Parameters.Add("@LocationId", System.Data.SqlDbType.Int).Value = (object)locationId ?? DBNull.Value;

                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new PetView
                        {
                            PetID = (int)reader["PetID"],
                            PetName = reader["PetName"].ToString(),
                            Age = (int)reader["Age"],
                            PetWeight = (decimal)reader["PetWeight"],
                            Gender = reader["Gender"].ToString(),
                            PetDescription = reader["PetDescription"].ToString(),
                            PetImage = reader["PetImage"].ToString(),
                            PostDate = Convert.ToDateTime(reader["PostDate"]),
                            StatusName = reader["StatusName"].ToString(),
                            TypeName = reader["TypeName"].ToString(),
                            BreedName = reader["BreedName"].ToString(),
                            LocationName = reader["LocationName"].ToString(),
                            PostedBy = reader["PostedBy"].ToString()
                        });
                    }
                }
            }

            return list;
        }



        public ActionResult Adopt(int id)
        {
            var vm = new AdoptViewModel();
            vm.Pet = LoadPetById(id);
            vm.Users = LoadUsers();
            return View(vm);
        }

        private PetView LoadPetById(int petId)
        {
            PetView pet = null;

            string sql = @"
SELECT TOP 1
       p.PetID, p.PetName, p.Age, p.PetWeight, p.Gender, p.PetDescription, p.PetImage, p.PostDate,
       s.StatusName, t.TypeName, b.BreedName, l.LocationName,
       (u.FirstName + ' ' + u.LastName) AS PostedBy
FROM   Pet p
JOIN   PetStatus   s ON p.StatusID   = s.StatusID
JOIN   PetType     t ON p.PetTypeID  = t.PetTypeID
JOIN   Breed       b ON p.BreedID    = b.BreedID
JOIN   PetLocation l ON p.LocationID = l.LocationID
JOIN   PetUser     u ON p.UserID     = u.UserID
WHERE  p.PetID = @PetID;";

            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@PetID", System.Data.SqlDbType.Int).Value = petId;

                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        pet = new PetView
                        {
                            PetID = (int)reader["PetID"],
                            PetName = reader["PetName"].ToString(),
                            Age = (int)reader["Age"],
                            PetWeight = (decimal)reader["PetWeight"],
                            Gender = reader["Gender"].ToString(),
                            PetDescription = reader["PetDescription"].ToString(),
                            PetImage = reader["PetImage"].ToString(),
                            PostDate = Convert.ToDateTime(reader["PostDate"]),
                            StatusName = reader["StatusName"].ToString(),
                            TypeName = reader["TypeName"].ToString(),
                            BreedName = reader["BreedName"].ToString(),
                            LocationName = reader["LocationName"].ToString(),
                            PostedBy = reader["PostedBy"].ToString()
                        };
                    }
                }
            }
            return pet;
        }

        private List<PetUser> LoadUsers()
        {
            var list = new List<PetUser>();
            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("SELECT UserID, FirstName, LastName, PhoneNum FROM PetUser ORDER BY FirstName, LastName", con))
            {
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new PetUser
                        {
                            UserID = (int)reader["UserID"],
                            FirstName = reader["FirstName"].ToString(),
                            LastName = reader["LastName"].ToString(),
                            PhoneNum = reader["PhoneNum"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        [HttpPost]
        public ActionResult Adopt(AdoptViewModel vm)
        {
            if (vm?.Pet?.PetID <= 0 || vm.SelectedUserId <= 0)
            {
                TempData["AdoptError"] = "Please choose a user.";
                vm.Users = LoadUsers();
                return View(vm);
            }
            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand())
            {
                cmd.Connection = con;
                con.Open();
                var tx = con.BeginTransaction();
                cmd.Transaction = tx;

                try
                {
                    cmd.CommandText = @"INSERT INTO Adoption (UserID, PetID, AdoptionDate) VALUES (@UserID, @PetID, GETDATE());";
                    cmd.Parameters.Add("@UserID", System.Data.SqlDbType.Int).Value = vm.SelectedUserId;
                    cmd.Parameters.Add("@PetID", System.Data.SqlDbType.Int).Value = vm.Pet.PetID;
                    cmd.ExecuteNonQuery();

                    cmd.Parameters.Clear();
                    cmd.CommandText = @"UPDATE p
                                SET p.StatusID = s.StatusID
                                FROM Pet p
                                JOIN PetStatus s ON s.StatusName = 'Adopted'
                                WHERE p.PetID = @PetID2;";
                    cmd.Parameters.Add("@PetID2", System.Data.SqlDbType.Int).Value = vm.Pet.PetID;
                    cmd.ExecuteNonQuery();

                    tx.Commit();
                    TempData["AdoptSuccess"] = "Adoption saved.";
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    TempData["AdoptError"] = "Error: " + ex.Message;
                    vm.Users = LoadUsers();
                    return View(vm);
                }
            }
            return RedirectToAction("Index");
        }

        public ActionResult Post()
        {
            var vm = new PostViewModel
            {
                Pet = new Pet(),
                Users = LoadUsers(),
                Types = LoadTypes(),
                Locations = LoadLocations(),
                Breeds = LoadBreeds(null),
                Genders = new List<string> { "Male", "Female"}
            };


            return View(vm);
        }

        [HttpPost]
        public ActionResult Post(PostViewModel vm)
        {
            void RefillLists()
            {
                vm.Users = LoadUsers();
                vm.Types = LoadTypes();
                vm.Breeds = LoadBreeds(null);
                vm.Locations = LoadLocations();
                vm.Genders = new List<string> { "Male", "Female" };
            }
            if (vm == null || vm.Pet == null || vm.SelectedUserId <= 0 ||string.IsNullOrWhiteSpace(vm.Pet.PetName) || !vm.SelectedTypeId.HasValue || !vm.SelectedBreedId.HasValue || !vm.SelectedLocationId.HasValue || string.IsNullOrWhiteSpace(vm.Pet.Gender))
            {
                TempData["Error"] = "Please complete all required fields.";
                RefillLists();
                return View(vm);
            }
            string path = null;
            var file = Request.Files["PetImage"];
            if (file != null && file.ContentLength > 0)
            {
                var fileName = Path.GetFileName(file.FileName);
                var folder = Server.MapPath("~/Content/Images");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                var fullPath = Path.Combine(folder, fileName);
                file.SaveAs(fullPath);
                path = "~/Content/Images/" + fileName;
            }
            string sql = "INSERT INTO Pet (PetName, PetTypeID, BreedID, LocationID, Age, PetWeight, Gender, " +
                "PetDescription, PetImage, UserID, StatusID, PostDate) " +
                "VALUES (@Name, @TypeId, @BreedId, @LocId, @Age, @Weight, @Gender, @Desc, @Image, @UserId," +
                "(SELECT StatusID FROM PetStatus WHERE StatusName = 'Available'), GETDATE());";
            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Name", vm.Pet.PetName);
                cmd.Parameters.AddWithValue("@TypeId", vm.SelectedTypeId.Value);
                cmd.Parameters.AddWithValue("@BreedId", vm.SelectedBreedId.Value);
                cmd.Parameters.AddWithValue("@LocId", vm.SelectedLocationId.Value);
                cmd.Parameters.AddWithValue("@Age", vm.Pet.Age);
                cmd.Parameters.AddWithValue("@Weight", vm.Pet.PetWeight);
                cmd.Parameters.AddWithValue("@Gender", vm.Pet.Gender);
                cmd.Parameters.AddWithValue("@Desc", (object)vm.Pet.PetDescription ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Image", (object)path ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UserId", vm.SelectedUserId);

                con.Open();
                cmd.ExecuteNonQuery();

            }
            return RedirectToAction("Pets");


        }

        public ActionResult Donate()
        {
            var vm = new DonateViewModel();
            vm.Users = LoadUsers();
            vm.Goal = 50000;
            vm.Total = GetTotal();
            vm.Percent = vm.Total / vm.Goal * 100;
            return View(vm);
        }

        public decimal GetTotal()
        {
            string sql = "SELECT SUM(Amount) FROM Donation";
            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        [HttpPost]
        public ActionResult Donate(DonateViewModel vm)
        {
            using(var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(@"INSERT INTO Donation(UserID, Amount, DonationDate) 
                                          VALUES(@uid, @amt, GETDATE())", con))
            {
                cmd.Parameters.AddWithValue("@uid", vm.SelectedUserId);
                cmd.Parameters.AddWithValue("@amt", vm.Donation.Amount);
                
                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Donate");
        }
    }
}