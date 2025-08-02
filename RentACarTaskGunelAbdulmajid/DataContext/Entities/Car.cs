namespace RentACarTaskGunelAbdulmajid.DataContext.Entities
{
    public class Car:BaseEntity
    {
        public int ModelId { get; set; }
        public Model Model { get; set; } = null!;
        public int BodyTypeId { get; set; }
        public BodyType BodyType { get; set; } = null!;
        public int VehicleTypeId { get; set; }
        public VehicleType VehicleType { get; set; } = null!;
        public int Luggage { get; set; } 
        public int CountOfSeats { get; set; }
        public int CountOfDoors { get; set; }
        public int HorsePower {  get; set; }
        public int Year { get; set; }
        public int EngineCapacity { get; set; }
        public double Price { get; set; }
        public string Color { get; set; } = string.Empty;
        public string CoverImageUrl { get; set; } = string.Empty;
        public List<CarImage> CarImages { get; set; }=new List<CarImage>();

    }
}
