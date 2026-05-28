using System;
using System.Collections.Generic;
using System.Text;

namespace ShoesWPF.Models
{
    public class User
    {
        public int Id { get; set; }

        public int RoleId { get; set; }
        public Role? Role { get; set; }

        public string FIO { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

    }
}
