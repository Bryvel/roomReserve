using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using roomReserve.Data;

namespace roomReserve.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class RoomsController : Controller
    {

        private readonly roomDbContext _dbContext;

        public RoomsController(roomDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet(Name = "rooms")]
        public async Task<IActionResult> GetRoomsAsync()
        {
            var products = await _dbContext.Rooms.ToListAsync();
            return View(products);
        }

    }
}
