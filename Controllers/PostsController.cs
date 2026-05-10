using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using findall.Dtos;
using findall.Models;
using findall.Models.Data;
using findall.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace findall.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PostsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly S3Service _s3Service;

        public PostsController(AppDbContext context, S3Service s3Service)
        {
            _context = context;
            _s3Service = s3Service;
        }

        // 1. GET: api/posts - Da vidimo sve objave
       [HttpGet]
        public async Task<ActionResult<List<Post>>> GetPosts()
        {
            var posts = await _context.Posts
                //.Include(p => p.User) // Učitaj korisnika koji je napravio post
                //U ovom slucaju ne trebamo koristiti include, jer smo dole dodali usera
                //.Include(p => p.Likes) // Učitaj lajkove
                //.Include(p => p.Comments) // Učitaj komentare
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new PostResponseDto
                {
                    Id = p.Id,
                    Caption = p.Caption,
                    MediaUrl = p.MediaUrl,
                    CreatedAt = p.CreatedAt,
                    Author = p.User.FirstName + " " + p.User.LastName,
                    LikesCount = p.Likes.Count, // Broj lajkova
                    Comments = p.Comments.Select(c => new CommentResponseDto
                    {
                        
                        Content = c.Content,
                        Author = c.User.FirstName + " " + c.User.LastName,
                        CreatedAt = c.CreatedAt
                    }).ToList()
                    // User = new
                    // {
                    //     p.User.Id,
                    //     p.User.FirstName,
                    //     p.User.LastName,
                    //     p.User.ProfilePictureUrl
                    // },
                    // LikesCount = p.Likes.Count, // Broj lajkova
                    // CommentsCount = p.Comments.Count // Broj komentara
                })
                .ToListAsync();

            return Ok(posts);
        }
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<PostResponseDto>> CreatePost([FromForm] CreatePostDto dto,  IFormFile file)
        {
            // Ovdje bi trebao dohvatiti trenutno prijavljenog korisnika (npr. preko JWT tokena)
            // Za sada ćemo hardkodirati UserId
           var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "user-123";

    if (file == null || file.Length == 0)
    {
        return BadRequest("Niste poslali fajl.");
    }

    string url = string.Empty;

    try
    {
        // Tvoj S3 servis odrađuje upload
        url = await _s3Service.UploadFileAsync(file);
    }
    catch (Exception ex)
    {
        return StatusCode(500, "Greška prilikom uploada na S3.");
    }

    var post = new Post
    {
        Caption = dto.Content, // Podatak iz form-data (Key: Content)
        MediaUrl = url,        // Link dobijen sa AWS-a
        UserId = userId,
        CreatedAt = DateTime.UtcNow
        
    };

    

    _context.Posts.Add(post);
    await _context.SaveChangesAsync();

    return Ok(post);
            

            
        }

        [Authorize]
        [HttpPost("{postId}/comment")]
        public async Task<ActionResult> CommentPost(int postId, CommentDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "user-123";
            var post = await _context.Posts.FindAsync(postId);
            if (post == null) return NotFound();

            var comment = new Comment
            {
                Content = dto.Content,
                UserId = userId,
                PostId = postId
            };
            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Comment added" });
            

            
        }
    }
}