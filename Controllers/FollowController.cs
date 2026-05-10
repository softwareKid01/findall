using System.Security.Claims;
using findall.Models;
using findall.Models.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace findall.Controllers
{
    [Authorize]
    [Route("api/users")]
    [ApiController]
    public class FollowController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FollowController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("{userId}/follow")]
        public async Task<IActionResult> FollowUser(string userId)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (currentUserId == userId) 
                return BadRequest("Ne možete pratiti sami sebe.");

            // Provjeri postoji li ciljni korisnik
            var targetUser = await _context.Users.FindAsync(userId);
            if (targetUser == null) return NotFound("Korisnik ne postoji.");

            // Provjeri pratiš li ga već (Toggle logika)
            var existingFollow = await _context.Follows
                .FirstOrDefaultAsync(f => f.FollowerId == currentUserId && f.FollowedId == userId);

            if (existingFollow == null)
            {
                // Ako nema zapisa, prati ga
                _context.Follows.Add(new Follow { FollowerId = currentUserId!, FollowedId = userId });
                await _context.SaveChangesAsync();
                return Ok(new { message = $"Sada pratite korisnika {targetUser.FirstName}" });
            }
            else
            {
                // Ako zapis postoji, otprati ga
                _context.Follows.Remove(existingFollow);
                await _context.SaveChangesAsync();
                return Ok(new { message = $"Više ne pratite korisnika {targetUser.FirstName}" });
            }
        }
    }
}