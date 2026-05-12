using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.IRepo
{
    public interface IAdminUser
    {
        Task<bool> AddAdminUser(AdminUser adminUser);
        Task<bool> Authenticate(AdminUser adminUser);

    }
}
