using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using u22571460_HW02.Models;

namespace u22571460_HW02.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {

            string connStr = ConfigurationManager.ConnectionStrings["RescuePetConn"].ConnectionString;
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

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}