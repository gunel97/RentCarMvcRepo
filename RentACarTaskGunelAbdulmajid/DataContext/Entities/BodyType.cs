namespace RentACarTaskGunelAbdulmajid.DataContext.Entities
{
    public class BodyType :BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public List<Car> Cars { get; set; }=new List<Car>();

    }
}
