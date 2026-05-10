using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace findall.Models.Data
{
    public class AppDbContext: IdentityDbContext<ApplicationUser>
    {
       public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Post> Posts { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Like> Likes { get; set; }
        public DbSet<Follow> Follows { get; set; }
        
        public DbSet<Message> Messages { get; set; }
        

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // OVO MORA BITI NA PRVOM MESTU!
            base.OnModelCreating(builder); 

            // 1. Kompozitni ključ za Lajkove (Korisnik + Post)
            builder.Entity<Like>()
                .HasKey(l => new { l.UserId, l.PostId });

            builder.Entity<Like>()
                .HasOne(l => l.User)
                .WithMany() // Možeš dodati listu lajkova u ApplicationUser ako želiš
                .HasForeignKey(l => l.UserId);

            builder.Entity<Like>()
                .HasOne(l => l.Post)
                .WithMany(p => p.Likes) // Dodaj public List<Like> Likes { get; set; } u Post model
                .HasForeignKey(l => l.PostId);

            // 2. Kompozitni ključ za Praćenje (Ko prati koga)
                builder.Entity<Follow>()
                    .HasKey(f => new { f.FollowerId, f.FollowedId }); // Kompozitni ključ

                builder.Entity<Follow>()
                    .HasOne(f => f.Follower)
                    .WithMany() // Možeš dodati List<Follow> Following u ApplicationUser ako želiš
                    .HasForeignKey(f => f.FollowerId)
                    .OnDelete(DeleteBehavior.Cascade);

                builder.Entity<Follow>()
                    .HasOne(f => f.Followed)
                    .WithMany() // Možeš dodati List<Follow> Followers u ApplicationUser ako želiš
                    .HasForeignKey(f => f.FollowedId)
                    .OnDelete(DeleteBehavior.Cascade);

            // 4. Konfiguracija za Poruke (Takođe dva ključa ka istoj tabeli usera)
            builder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Message>()
                .HasOne(m => m.Receiver)
                .WithMany()
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.Entity<Follow>()
                .HasKey(f => new { f.FollowerId, f.FollowedId }); // Kompozitni ključ

            builder.Entity<Follow>()
                .HasOne(f => f.Follower)
                .WithMany() // Možeš dodati List<Follow> Following u ApplicationUser ako želiš
                .HasForeignKey(f => f.FollowerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Follow>()
                .HasOne(f => f.Followed)
                .WithMany() // Možeš dodati List<Follow> Followers u ApplicationUser ako želiš
                .HasForeignKey(f => f.FollowedId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany() // Korisnik može poslati mnogo poruka
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict); // Važno: Restrict sprečava kaskadno brisanje

    // Konfiguracija za Primaoca (Receiver)
            builder.Entity<Message>()
                .HasOne(m => m.Receiver)
                .WithMany() // Korisnik može primiti mnogo poruka
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);
        } 
    }
}