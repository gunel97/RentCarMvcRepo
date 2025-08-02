using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentACarTaskGunelAbdulmajid.DataContext;
using RentACarTaskGunelAbdulmajid.Models;

namespace RentACarTaskGunelAbdulmajid.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _dbContext;

        public HomeController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IActionResult Index()
        {
            var cars = _dbContext.Cars.Include(x=>x.BodyType).Include(x=>x.VehicleType).Include(x=>x.Model).ThenInclude(m=>m.Brand).ToList();
            var bodyTypes = _dbContext.BodyTypes.ToList();
            var vehicleTypes = _dbContext.VehicleTypes.ToList();
            var testimonials = _dbContext.Testimonials.Include(x=>x.Customer).ToList();
            var statistic = _dbContext.Statistics.FirstOrDefault();
            var statisticImage = _dbContext.StatisticImages.FirstOrDefault();
            var posts = _dbContext.Posts.ToList();
            var faqs = _dbContext.Faqs.ToList();

            var homeViewModel = new HomeViewModel
            {
                Cars = cars,
                BodyTypes = bodyTypes,
                VehicleTypes = vehicleTypes,
                Testimonials = testimonials,
                Statistic = statistic,
                StatisticImage = statisticImage,
                Posts=posts,
                Faqs=faqs
            };

            return View(homeViewModel);
        }

    }
}
