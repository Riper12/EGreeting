using EGreeting.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EGreeting.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<GreetingCard> GreetingCards { get; set; }
        public DbSet<SentGreeting> SentGreetings { get; set; }
        public DbSet<Reminder> Reminders { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // SentGreeting → Sender
            builder.Entity<SentGreeting>()
                .HasOne(g => g.Sender)
                .WithMany(u => u.SentGreetings)
                .HasForeignKey(g => g.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            // SentGreeting → Recipient
            builder.Entity<SentGreeting>()
                .HasOne(g => g.Recipient)
                .WithMany(u => u.ReceivedGreetings)
                .HasForeignKey(g => g.RecipientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed Greeting Cards
            builder.Entity<GreetingCard>().HasData(
                new GreetingCard { Id = 1, Title = "Happy Birthday!", Category = "Birthday", ImageUrl = "/images/cards/birthday1.svg", Description = "Wishing you a wonderful birthday", IsActive = true },
                new GreetingCard { Id = 2, Title = "Birthday Bash", Category = "Birthday", ImageUrl = "/images/cards/birthday2.svg", Description = "Have an amazing celebration", IsActive = true },
                new GreetingCard { Id = 3, Title = "Happy Anniversary", Category = "Anniversary", ImageUrl = "/images/cards/anniversary1.svg", Description = "Congratulations on your special day", IsActive = true },
                new GreetingCard { Id = 4, Title = "Work Anniversary", Category = "Anniversary", ImageUrl = "/images/cards/anniversary2.svg", Description = "Celebrating your journey with us", IsActive = true },
                new GreetingCard { Id = 5, Title = "Congratulations!", Category = "Achievement", ImageUrl = "/images/cards/achievement1.svg", Description = "Well done on your achievement", IsActive = true },
                new GreetingCard { Id = 6, Title = "Outstanding Performance", Category = "Achievement", ImageUrl = "/images/cards/achievement2.svg", Description = "You are a star!", IsActive = true },
                new GreetingCard { Id = 7, Title = "Best Wishes on Your Wedding", Category = "Wedding", ImageUrl = "/images/cards/wedding1.svg", Description = "Wishing you a lifetime of happiness", IsActive = true },
                new GreetingCard { Id = 8, Title = "Sending You Flowers", Category = "Flower", ImageUrl = "/images/cards/flower1.svg", Description = "These flowers are for you", IsActive = true },
                new GreetingCard { Id = 9, Title = "A Gift For You", Category = "Gift", ImageUrl = "/images/cards/gift1.svg", Description = "A small token of appreciation", IsActive = true },
                new GreetingCard { Id = 10, Title = "Festival Greetings", Category = "Festival", ImageUrl = "/images/cards/festival1.svg", Description = "Wishing you joy this festive season", IsActive = true }
            );
        }
    }
}
