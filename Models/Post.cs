using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace findall.Models
{
    public class Post
    {
        public int Id { get; set; }
    public string? Caption { get; set; } // Tekst opisa slike
    public string MediaUrl { get; set; } = string.Empty; // Link slike/videa
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
/// <summary>
/// //////////////////////////////////////////////////////////////
/// </summary>
    // Strani ključ (Foreign Key)
    public string UserId { get; set; }
    public ApplicationUser User { get; set; }

    // Veze
    public ICollection<Comment> Comments { get; set; }
    public ICollection<Like> Likes { get; set; } = [];
    }

    
}