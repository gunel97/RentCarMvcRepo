using Microsoft.Identity.Client;

namespace RentACarTaskGunelAbdulmajid.DataContext.Entities
{
    public class CarImage :BaseEntity
    {
        public string Url { get; set; }=string.Empty;
        public int CarId { get; set; }
        public Car Car { get; set; } = null!;
    }
}
