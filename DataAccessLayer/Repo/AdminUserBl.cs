using DataAccessLayer.IRepo;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.Repo
{
    public class AdminUserBl : IAdminUser
    {
        public readonly UserDetailDbContext _db;
        public AdminUserBl(UserDetailDbContext db)
        {
            _db = db;
        }

        public async Task<bool> AddAdminUser(AdminUser adminUser)
        {
            _db.Admin.Add(adminUser);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Authenticate(AdminUser adminUser)
        {
            var user = await _db.Admin.FirstOrDefaultAsync(a => a.EmailId == adminUser.EmailId && a.Password == adminUser.Password);
            return user != null;
        }

    }
}
