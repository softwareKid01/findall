using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace findall.Dtos
{
    public class CommentResponseDto
    {
    
    public string? Content { get; set; } = string.Empty;
    public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
    public string? Author { get; set; }
    }
}