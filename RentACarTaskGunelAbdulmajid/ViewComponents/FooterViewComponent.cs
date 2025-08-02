using Microsoft.AspNetCore.Mvc;
using RentACarTaskGunelAbdulmajid.DataContext;
using RentACarTaskGunelAbdulmajid.Models;

namespace RentACarTaskGunelAbdulmajid.ViewComponents
{
    public class FooterViewComponent:ViewComponent
    {
        private readonly AppDbContext _dbContext;

        public FooterViewComponent(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var socials = _dbContext.Socials.ToList();
            var bio = _dbContext.Bios.FirstOrDefault();

            var footerViewModel = new FooterViewModel
            {
                Socials = socials,
                Bio = bio
            };

            return View(footerViewModel);
        }
    }
}
