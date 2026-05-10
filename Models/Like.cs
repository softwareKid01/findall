using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace findall.Models
{
    public class Like
    {
        // Nema svoj ID, primarni ključ će biti kombinacija (UserId, PostId)
    // jer jedan korisnik može lajkati jedan post samo jednom!
    public string UserId { get; set; }
    public ApplicationUser User { get; set; }

    public int PostId { get; set; }
    public Post Post { get; set; }
    }
}