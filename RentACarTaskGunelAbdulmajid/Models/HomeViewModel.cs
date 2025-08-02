using RentACarTaskGunelAbdulmajid.DataContext.Entities;

namespace RentACarTaskGunelAbdulmajid.Models
{
    public class HomeViewModel
    {
        public List<Car> Cars { get; set; } = [];
        public List<BodyType> BodyTypes { get; set; } = [];
        public List<VehicleType> VehicleTypes { get; set; } = [];
        public List<Testimonial> Testimonials { get; set; } = [];
        public List<Post> Posts { get; set; } = [];
        public List<Faq> Faqs { get; set; } = [];
        public Statistic Statistic { get; set; } = null!;
        public StatisticImage StatisticImage { get; set; } = null!; 
    }
}
