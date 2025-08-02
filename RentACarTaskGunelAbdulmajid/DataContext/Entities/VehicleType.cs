namespace RentACarTaskGunelAbdulmajid.DataContext.Entities
{
    public class VehicleType:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string IconUrl {  get; set; }=string.Empty;
        public List<Car> Cars { get; set; } = new List<Car>();
    }
}
