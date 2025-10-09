using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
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

            try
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
                string query = @"SELECT TOP 5(u.FirstName + ' ' + u.LastName) AS FullName,
            p.PetName, a.AdoptionDate FROM Adoption a INNER JOIN PetUser u ON a.UserID = u.UserID
            INNER JOIN Pet p ON a.PetID = p.PetID ORDER BY a.AdoptionDate DESC";

                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            rows.Add(new AdoptionRow
                            {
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
            catch (Exception ex) 
            {
                ViewBag.Error = "Error: " + ex.Message;
                return View(new HomeViewModel { AdoptedCount = 0, RecentAdoptions = new List<AdoptionRow>() });
            }

        }

        public ActionResult Pets(PetViewModel vm)
        {



            vm.Types = LoadTypes();
            vm.Locations = LoadLocations();
            vm.Breeds = LoadBreeds(vm.SelectedTypeId);
            vm.Pets = LoadPets(vm.SelectedTypeId, vm.SelectedBreedId, vm.SelectedLocationId);
            return View(vm);
        }

        private List<PetType> LoadTypes()
        {
            try
            {
                var list = new List<PetType>();
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("SELECT PetTypeID, TypeName FROM PetType ORDER BY TypeName", con))
                {
                    con.Open();
                    using (var reader = cmd.ExecuteReader())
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
            catch (Exception ex) 
            {
                ViewBag.Error = "Could not load types. " + ex.Message;
                return new List<PetType>();
            }

        }
        private List<PetLocation> LoadLocations()
        {
            try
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
            catch (Exception ex)
            {
                ViewBag.Error = "Could not load location. " + ex.Message;
                return new List<PetLocation>();
            }

        }
        private List<Breed> LoadBreeds(int? typeId)
        {
            try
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
                                BreedID = (int)reader["BreedID"],
                                BreedName = reader["BreedName"].ToString(),
                                PetTypeID = (int)reader["PetTypeID"]
                            });
                        }
                    }
                }
                return list;
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Could not load breeds. " + ex.Message;
                return new List<Breed>();
            }

        }
        private List<Adopted> Adopters()
        {
            try
            {
                var adopters = new List<Adopted>();
                string sql = @"SELECT a.PetID, (u.FirstName + ' ' + u.LastName) AS Adopters FROM Adoption a INNER JOIN PetUser u ON a.UserID = u.UserID";
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(sql, con))
                {
                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            adopters.Add(new Adopted
                            {
                                PetId = (int)reader["PetID"],
                                UserName = reader["Adopters"].ToString()
                            });

                        }
                    }
                }
                return adopters;
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Could not load adopters. " + ex.Message;
                return new List<Adopted>();
            }

        }
        private List<PetView> LoadPets(int? typeId, int? breedId, int? locationId)
        {
            try
            {
                var list = new List<PetView>();
                string sql = @"SELECT p.PetID, p.PetName, p.Age, p.PetWeight, p.Gender, p.PetDescription, p.PetImage, p.PostDate, s.StatusName, t.TypeName, b.BreedName, l.LocationName, (u.FirstName + ' ' + u.LastName) AS PostedBy 
                        FROM Pet p INNER JOIN PetStatus s ON p.StatusID = s.StatusID
                        INNER JOIN PetType t ON t.PetTypeID = p.PetTypeID
                        INNER JOIN Breed b ON b.BreedID = p.BreedID
                        INNER JOIN PetLocation l ON l.LocationID = p.LocationID
                        INNER JOIN PetUser u ON u.UserID = p.UserID
                        WHERE (@TypeId   IS NULL OR p.PetTypeID  = @TypeId)
                        AND (@BreedId    IS NULL OR p.BreedID    = @BreedId)
                        AND (@LocationId IS NULL OR p.LocationID = @LocationId)
                        ORDER BY p.PetName";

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
                var adopters = Adopters();
                foreach (var p in list)
                {
                    var a = adopters.FirstOrDefault(x => x.PetId == p.PetID);
                    p.AdoptedBy = a?.UserName;
                }


                return list;
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Could not load pets. " + ex.Message;
                return new List<PetView>();
            }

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
            try
            {
                PetView pet = null;

                string sql = @"SELECT TOP 1 p.PetID, p.PetName, p.Age, p.PetWeight, p.Gender, p.PetDescription, p.PetImage, p.PostDate, s.StatusName, t.TypeName, b.BreedName, l.LocationName, (u.FirstName + ' ' + u.LastName) AS PostedBy
                        FROM   Pet p INNER JOIN   PetStatus   s ON p.StatusID   = s.StatusID
                        INNER JOIN   PetType     t ON p.PetTypeID  = t.PetTypeID
                        INNER JOIN   Breed       b ON p.BreedID    = b.BreedID
                        INNER JOIN   PetLocation l ON p.LocationID = l.LocationID
                        INNER JOIN   PetUser     u ON p.UserID     = u.UserID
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
            catch (Exception ex)
            {
                ViewBag.Error = "Could not load pet. " + ex.Message;
                return null;
            }

        }

        private List<PetUser> LoadUsers()
        {
            try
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
            catch (Exception ex)
            {
                ViewBag.Error = "Could not load users. " + ex.Message;
                return new List<PetUser>();
            }

        }

        [HttpPost]
        public ActionResult Adopt(AdoptViewModel vm)
        {
            if (vm?.Pet?.PetID <= 0 || vm.SelectedUserId <= 0)
            {
                ViewBag.Error = "Please choose a user.";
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
                    ViewBag.Success = "Adoption saved.";
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    ViewBag.Error = "Error: " + ex.Message;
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
            try
            {
                if (vm == null || vm.Pet == null || vm.SelectedUserId <= 0 || string.IsNullOrWhiteSpace(vm.Pet.PetName) || !vm.SelectedTypeId.HasValue || !vm.SelectedBreedId.HasValue || !vm.SelectedLocationId.HasValue || string.IsNullOrWhiteSpace(vm.Pet.Gender))
                {
                    ViewBag.Error = "Please complete all required fields.";
                    RefillLists();
                    return View(vm);
                }
                string path = null;
                var file = Request.Files["PetImage"];
                if (file != null && file.ContentLength > 0)
                {
                    var ext = Path.GetExtension(file.FileName);
                    var allowed = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                    if (!allowed.Contains(ext, StringComparer.OrdinalIgnoreCase))
                    {
                        ViewBag.Error = "Only image files are allowed (jpg, png, gif, webp).";
                        RefillLists();
                        return View(vm);
                    }
                    var imagesFolder = Server.MapPath("~/Images");
                    if (!Directory.Exists(imagesFolder)) Directory.CreateDirectory(imagesFolder);


                    var baseName = Path.GetFileNameWithoutExtension(file.FileName);
                    var unique = $"{baseName}_{Guid.NewGuid():N}{ext}";
                    var fullPath = Path.Combine(imagesFolder, unique);

                    file.SaveAs(fullPath);
                    path = unique;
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
            catch (Exception ex) {
                ViewBag.Error = "Error posting pet. " + ex.Message;
                RefillLists();
                return View(vm);
            }
        }

        public ActionResult Donate()
        {
            var vm = new DonateViewModel();
            vm.Users = LoadUsers();
            vm.Goal = 150000;
            vm.Total = GetTotal();
            vm.Percent = Math.Round(vm.Total / vm.Goal * 100, 1);
            return View(vm);
        }

        public decimal GetTotal()
        {
            try
            {
                string sql = "SELECT SUM(Amount) FROM Donation";
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(sql, con))
                {
                    con.Open();
                    return Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Could not calculate total donations. " + ex.Message;
                return 0;
            }

        }

        [HttpPost]
        public ActionResult Donate(DonateViewModel vm)
        {
            try
            {
                if (vm == null || vm.SelectedUserId <= 0 || vm.Donation == null || vm.Donation.Amount <= 0)
                {
                    ViewBag.Error = "Please select a user and enter a valid amount.";
                    vm = vm ?? new DonateViewModel();
                    vm.Users = LoadUsers();
                    vm.Goal = 150000;
                    vm.Total = GetTotal();
                    vm.Percent = vm.Goal == 0 ? 0 : Math.Round((vm.Total / vm.Goal) * 100m, 1);
                    return View(vm);
                }
                using (var con = new SqlConnection(connStr))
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
            catch (Exception ex)
            {
                ViewBag.Error = "Could not save donation. " + ex.Message;
                vm.Users = LoadUsers();
                vm.Goal = 150000;
                vm.Total = GetTotal();
                vm.Percent = vm.Goal == 0 ? 0 : Math.Round((vm.Total / vm.Goal) * 100m, 1);
                return View(vm);
            }

        }
    }
}