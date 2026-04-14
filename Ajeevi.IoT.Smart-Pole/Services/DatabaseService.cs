using Ajeevi.IoT.Smart_Pole.Data;
using Ajeevi.IoT.Smart_Pole.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;

namespace Ajeevi.IoT.Smart_Pole.Services
{
    public class DatabaseService
    {
        private readonly ApplicationDBContext _context;

        public DatabaseService(ApplicationDBContext context)
        {
            _context = context;
        }

        public string CreateDB()
        {
            try
            {
                _context.Database.EnsureCreated();

                AddDefaultUser();

                return "Success";
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }

        public void AddDefaultUser()
        {
            if (!_context.tbl_Users.Any(a => a.Id > 0))
            {
                tbl_User umodel = new tbl_User();
                umodel.Id = Tools.GenerateId();
                umodel.Name = "Mohan";
                umodel.UserName = "admin";
                umodel.Password = "admin@123";
                umodel.Email = "admin@gmail.com";
                umodel.Mobile = "+91-9818476105";
                umodel.RegDate = DateTime.Now;
                umodel.Status = true;
                umodel.Role = "MASTER";
                _context.tbl_Users.Add(umodel);

                _context.SaveChanges();
            }
        }
    }
}