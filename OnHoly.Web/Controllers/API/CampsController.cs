using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnHoly.Web.Data;

namespace OnHoly.Web.Controllers.API
{
    [ApiController]
    [Route("api/[controller]")]
    public class CampsController : ControllerBase
    {
        private readonly DataContext _context;
        public CampsController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetCamps()
        {
            return Ok(_context.Camps
            .Include(c => c.Districts)
            .ThenInclude(d => d.Churches));
        }
    }

}
