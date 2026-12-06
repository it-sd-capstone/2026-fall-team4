using EventTicketFlow.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EventTicketFlow.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Using restrict so that an event, ticket type, or customer that already
            // has sales can't be deleted, so purchase history is never wiped by accident.
            modelBuilder.Entity<TicketType>()
                .HasOne(t => t.Event).WithMany()
                .HasForeignKey(t => t.EventId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PurchasedTicket>()
                .HasOne(p => p.TicketType).WithMany()
                .HasForeignKey(p => p.TicketTypeId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PurchasedTicket>()
                .HasOne(p => p.Customer).WithMany(c => c.Tickets)
                .HasForeignKey(p => p.CustomerId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Discount>()
                .HasIndex(c => c.Code)
                .IsUnique();

            modelBuilder.Entity<Category>()
                .HasIndex(c => c.Name)
                .IsUnique();

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Entertainment" },
                new Category { Id = 2, Name = "Festivals" },
                new Category { Id = 3, Name = "Competitions" },
                new Category { Id = 4, Name = "Community" }
            );

            modelBuilder.Entity<Photo>().HasIndex(p => p.FileName)
                .IsUnique();

            modelBuilder.Entity<Photo>().HasData(
                new Photo { Id = 1, Name = "Winter Lights Festival", FileName = "winter-lights-festival.jpg" },
                new Photo { Id = 2, Name = "Comedy Night", FileName = "comedy-night.jpg" },
                new Photo { Id = 3, Name = "Movie Night", FileName = "movie-night.jpg" },
                new Photo { Id = 4, Name = "Music Festival", FileName = "music-festival.jpg" },
                new Photo { Id = 5, Name = "Tortoise Race", FileName = "tortoise-race.jpg" },
                new Photo { Id = 6, Name = "Sandwich Contest", FileName = "sandwich-contest.jpg" },
                new Photo { Id = 7, Name = "Card Show", FileName = "card-show.jpg" },
                new Photo { Id = 8, Name = "Meet and Greet", FileName = "meet-and-greet.jpg" },
                new Photo { Id = 9, Name = "Tech Showdown", FileName = "tech-showdown.jpg" },
                new Photo { Id = 10, Name = "Coding Bootcamp", FileName = "coding-bootcamp.jpg" });
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<TicketType> TicketTypes { get; set; }
        public DbSet<PurchasedTicket> PurchasedTickets { get; set; }
        public DbSet<Settings> Settings { get; set; }
        public DbSet<Discount> Discounts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Photo> Photos { get; set; }
    }
}