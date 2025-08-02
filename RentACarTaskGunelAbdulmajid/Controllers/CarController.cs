using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentACarTaskGunelAbdulmajid.DataContext;
using RentACarTaskGunelAbdulmajid.Models;

namespace RentACarTaskGunelAbdulmajid.Controllers
{
    public class CarController : Controller
    {
        private readonly AppDbContext _dbContext;
        public CarController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public IActionResult Index()
        {
            var cars = _dbContext.Cars.Include(x => x.BodyType).Include(x => x.VehicleType)
                .Include(x => x.Model).ThenInclude(m => m.Brand).Take(3).ToList();
            var bodyTypes = _dbContext.BodyTypes.ToList();
            var vehicleTypes = _dbContext.VehicleTypes.ToList();
            ViewBag.ProductCount = _dbContext.Cars.Count();

            var carViewModel = new CarViewModel
            {
                Cars = cars,
                VehicleTypes = vehicleTypes,
                BodyTypes = bodyTypes,
            };

            return View(carViewModel);
        }

        public IActionResult Partial(int skip)
        {
            var cars = _dbContext.Cars.Include(x => x.BodyType).Include(x => x.VehicleType)
                .Include(x => x.Model).ThenInclude(m => m.Brand).Skip(skip).Take(3).ToList();

            return PartialView("_CarPartialLoadMore", cars);
        }
    }
}
