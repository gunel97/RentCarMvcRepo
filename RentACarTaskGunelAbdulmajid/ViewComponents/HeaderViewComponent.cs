using Microsoft.AspNetCore.Mvc;
using RentACarTaskGunelAbdulmajid.DataContext;
using RentACarTaskGunelAbdulmajid.Models;

namespace RentACarTaskGunelAbdulmajid.ViewComponents
{
    public class HeaderViewComponent:ViewComponent
    {
        private readonly AppDbContext _dbContext;

        public HeaderViewComponent(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var socials = _dbContext.Socials.ToList();
            var bio = _dbContext.Bios.FirstOrDefault();

            var headerViewModel = new HeaderViewModel
            {
                Socials = socials,
                Bio = bio
            };

            return View(headerViewModel);
        }
    }
}
