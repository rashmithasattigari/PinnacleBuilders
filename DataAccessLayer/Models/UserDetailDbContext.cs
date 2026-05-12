using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.Models
{
    public class UserDetailDbContext :DbContext
    {
        public UserDetailDbContext(DbContextOptions<UserDetailDbContext> dbContextOptions) : base(dbContextOptions) { }
        public DbSet<UserDetail> Users { get; set; }
        public DbSet<AdminUser> Admin { get; set; }



    }
}
