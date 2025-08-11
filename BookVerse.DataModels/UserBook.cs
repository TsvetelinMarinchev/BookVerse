using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace BookVerse.DataModels
{
    public class UserBook
    {
        public string UserId { get; set; } = null!;
        public int BookId { get; set; }

       
        public IdentityUser User { get; set; } = null!;
        public Book Book { get; set; } = null!;
    }
}
