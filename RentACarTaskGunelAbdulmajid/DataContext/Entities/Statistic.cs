namespace RentACarTaskGunelAbdulmajid.DataContext.Entities
{
    public class Statistic:BaseEntity
    {
        public string Title { get; set; }=string.Empty;
        public string Description { get; set; }= string.Empty;
        public int CompletedOrdersCount {  get; set; }
        public int CustomerCount { get; set; }
        public int VehiclesCount { get; set; }
        public int ExperienceYear { get; set; }

    }
}
