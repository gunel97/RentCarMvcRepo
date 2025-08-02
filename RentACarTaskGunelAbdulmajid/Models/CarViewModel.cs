using RentACarTaskGunelAbdulmajid.DataContext.Entities;

namespace RentACarTaskGunelAbdulmajid.Models
{
    public class CarViewModel
    {
        public List<Car> Cars { get; set; } = [];
        public List<VehicleType> VehicleTypes { get; set; } = [];
        public List<BodyType> BodyTypes { get; set; } = [];
    }
}
