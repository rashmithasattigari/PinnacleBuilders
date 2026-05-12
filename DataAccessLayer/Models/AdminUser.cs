using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DataAccessLayer.Models
{
    public class AdminUser
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(25)]
        public int EmailId { get; set; }
        [Required]
        [StringLength(15)]
        public string Password { get; set; }

    }
}
