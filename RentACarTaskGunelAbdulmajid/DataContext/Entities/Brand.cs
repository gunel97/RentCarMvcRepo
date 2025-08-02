namespace RentACarTaskGunelAbdulmajid.DataContext.Entities
{
    public class Brand : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public List<Model> Models { get; set; } = new List<Model>();
    }
}
