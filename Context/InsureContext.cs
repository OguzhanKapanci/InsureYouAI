using InsureYouAI.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace InsureYouAI.Context;

public class InsureContext : IdentityDbContext<AppUser>
{
    public InsureContext(DbContextOptions<InsureContext> options)
        : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PricingPlan>()
            .Property(x => x.Price)
            .HasPrecision(18, 2);
    }

    public DbSet<About> Abouts => Set<About>();
    public DbSet<AboutItem> AboutItems => Set<AboutItem>();
    public DbSet<Article> Articles => Set<Article>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<PricingPlan> PricingPlans => Set<PricingPlan>();
    public DbSet<Slider> Sliders => Set<Slider>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Testimonial> Testimonials => Set<Testimonial>();
    public DbSet<TrailerVideo> TrailerVideos => Set<TrailerVideo>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<InsureService> InsureServices => Set<InsureService>();
    public DbSet<PricingPlanItem> PricingPlanItems => Set<PricingPlanItem>();
    public DbSet<Gallery> Galleries => Set<Gallery>();

}
