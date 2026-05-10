using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace findall.Models
{
    public class Follow
    {
        // ID korisnika koji klikće "Follow"
        public string FollowerId { get; set; } = string.Empty;
        public ApplicationUser? Follower { get; set; }

        // ID korisnika kojeg prate
        public string FollowedId { get; set; } = string.Empty;
        public ApplicationUser? Followed { get; set; }

        public DateTime FollowedAt { get; set; } = DateTime.UtcNow;
    }
}