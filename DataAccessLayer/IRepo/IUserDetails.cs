using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.IRepo
{
    public interface IUserDetails
    {
        Task<bool> AddUser(UserDetail user);
        Task<bool> EditUser(UserDetail user);
        Task<bool> DeleteUser(int userId);
        Task<UserDetail> GetUserById(int userId);
        Task<IEnumerable<UserDetail>> GetAllUsers();
    }
}
