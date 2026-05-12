using DataAccessLayer.IRepo;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.Repo
{
    public class UserDetailBl : IUserDetails
    {
        public readonly UserDetailDbContext _db;
        public UserDetailBl(UserDetailDbContext db)
        {
            _db = db;
        }

        public async Task<bool> AddUser(UserDetail user)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteUser(int userId)
        {
            var user = await _db.Users.FindAsync(userId);
            if (user == null) return false;
            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<UserDetail>> GetAllUsers()
        {
            return await _db.Users.ToListAsync();
        }

        public async Task<UserDetail> GetUserById(int userId)
        {
            return await _db.Users.FindAsync(userId);
        }

        public async Task<bool> EditUser(UserDetail user)
        {
            var existingUser = await _db.Users.FindAsync(user.Id);
            if (existingUser == null) return false;
            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.EmailId = user.EmailId;
            existingUser.Max_Budget = user.Max_Budget;
            existingUser.Phone = user.Phone;
            existingUser.Location = user.Location;
            existingUser.Property_Type = user.Property_Type;
            _db.Users.Update(existingUser);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
