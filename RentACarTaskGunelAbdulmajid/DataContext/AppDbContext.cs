using Microsoft.EntityFrameworkCore;
using RentACarTaskGunelAbdulmajid.DataContext.Entities;

namespace RentACarTaskGunelAbdulmajid.DataContext
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options) { }
     
        public DbSet<Car> Cars { get; set; }
        public DbSet<BodyType> BodyTypes { get; set; }  
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Model> Models { get; set; }
        public DbSet<VehicleType> VehicleTypes {  get; set; }
        public DbSet<CarImage> CarImages { get; set; }
        public DbSet<Bio> Bios { get; set; }
        public DbSet<Social> Socials { get; set; }
        public DbSet<Editor> Editors { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Testimonial> Testimonials { get; set; }
        public DbSet<Statistic> Statistics {  get; set; }
        public DbSet<StatisticImage> StatisticImages { get; set; }
        public DbSet<Faq> Faqs { get; set; }

    }
}
