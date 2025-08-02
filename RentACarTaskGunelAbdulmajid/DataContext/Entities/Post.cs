namespace RentACarTaskGunelAbdulmajid.DataContext.Entities
{
    public class Post:BaseEntity
    {
        public string Title { get; set; }=string.Empty;
        public string Content { get; set; } = string.Empty;
        public int EditorId { get; set; }
        public Editor Editor { get; set; } = null!;
        public DateTime PublishedDate { get; set; }
        public string Topic { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CoverImageUrl { get; set; } = string.Empty;
    }
}
