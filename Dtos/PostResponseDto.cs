using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace findall.Dtos
{
    public class PostResponseDto
    {
        public int Id { get; set; }
    public string Caption { get; set; }
    public string MediaUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Author { get; set; }
    public int LikesCount { get; set; }
    public List<CommentResponseDto> Comments { get; set; }
    }
}