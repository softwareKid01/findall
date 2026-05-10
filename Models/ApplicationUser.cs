using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace findall.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? ProfilePictureUrl { get; set; } // URL slike sa Cloudinary/Azure
    public string? Bio { get; set; }

    // Navigacioni property-ji (Veze)
    public ICollection<Post> Posts { get; set; }
    public ICollection<Like> Likes { get; set; }
    public ICollection<Comment> Comments { get; set; }
    
    // Za Follow sistem (Self-referencing Many-to-Many)
    public ICollection<Follow> Followers { get; set; } // Oni koji prate Amara
    public ICollection<Follow> Following { get; set; } // Oni koje Amar prati
    }
}