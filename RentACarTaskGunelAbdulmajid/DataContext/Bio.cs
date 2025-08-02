using RentACarTaskGunelAbdulmajid.DataContext.Entities;

namespace RentACarTaskGunelAbdulmajid.DataContext
{
    public class Bio:BaseEntity
    {
        public string LogoUrl { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string EmailIconUrl {  get; set; } = string.Empty;
        public string Phone1 {  get; set; } = string.Empty;
        public string Phone2 { get; set; } = string.Empty;
        public string PhoneIconUrl { get; set; } = string.Empty;
        public string Address {  get; set; } = string.Empty;
        public string AddressIconUrl {  get; set; } = string.Empty;
        public string BrochureUrl {  get; set; } = string.Empty;
        public string PdfIconUrl {  get; set; } = string.Empty;
        public string About { get; set; } = string.Empty;   
    }
}
