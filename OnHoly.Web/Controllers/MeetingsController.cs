using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnHoly.Web.Data;
using OnHoly.Web.Data.Entities;

namespace OnHoly.Web.Controllers
{
    [Authorize(Roles = "Teacher,Member")]
    public class MeetingsController : Controller
    {
        private readonly DataContext _context;

        public MeetingsController(DataContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {

            return View(await _context.Meetings
                 .Include(c => c.Assistances)
                 .ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Meeting meeting = await _context.Meetings
                .Include(c => c.Assistances)
                .Include(c => c.Church)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (meeting == null)
            {
                return NotFound();
            }

            return View(meeting);
        }
    }
}
