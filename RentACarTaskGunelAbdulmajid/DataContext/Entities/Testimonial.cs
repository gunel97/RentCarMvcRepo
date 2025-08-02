namespace RentACarTaskGunelAbdulmajid.DataContext.Entities
{
    public class Testimonial:BaseEntity
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
        public string Description { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string CoverImageUrl {  get; set; } = string.Empty;
    }
}
