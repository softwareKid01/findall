using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace findall.Models
{
    public class Comment
    {
        public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string UserId { get; set; }
    public ApplicationUser User { get; set; }

    public int PostId { get; set; }
    public Post Post { get; set; }
    }
}