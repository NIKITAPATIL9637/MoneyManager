using Microsoft.AspNetCore.Mvc;
using MoneyManager.Core.Models;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace MoneyManager.Controllers
{
    public class ContactController : Controller
    {
        private readonly string _connectionString;

        // Constructor to get connection string from appsettings.json
        public ContactController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpGet]
        public IActionResult ContactUs()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ContactUs(ContactUsViewModel model)
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = @"INSERT INTO ContactUs (Name, Email, Subject, Message) 
                                     VALUES (@Name, @Email, @Subject, @Message)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Name", model.Name);
                    cmd.Parameters.AddWithValue("@Email", model.Email);
                    cmd.Parameters.AddWithValue("@Subject", model.Subject);
                    cmd.Parameters.AddWithValue("@Message", model.Message);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                ViewBag.Message = "Thank you! Your message has been saved.";
                return View();
            }

            return View(model);
        }
    }
}
