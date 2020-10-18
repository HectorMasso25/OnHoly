using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OnHoly.Common.Requests;
using OnHoly.Common.Responses;
using OnHoly.Web.Data;
using OnHoly.Web.Data.Entities;
using OnHoly.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace OnHoly.Web.Controllers.API
{
    [ApiController]
    [Route("api/[controller]")]
    public class MeetingsController : ControllerBase
    {
        private readonly IUserHelper _userHelper;
        private readonly IConfiguration _configuration;
        private readonly IBlobHelper _blobHelper;
        private readonly IMailHelper _mailHelper;
        private readonly IConverterHelper _converterHelper;
        private readonly DataContext _context;

        public MeetingsController(
            IUserHelper userHelper,
            IConfiguration configuration,
             IBlobHelper blobHelper,
             IMailHelper mailHelper,
             IConverterHelper converterHelper,
             DataContext context)
        {
            _userHelper = userHelper;
            _configuration = configuration;
            _blobHelper = blobHelper;
            _mailHelper = mailHelper;
            _converterHelper = converterHelper;
            _context = context;
        }
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        public async Task<IActionResult> GetMeetings()
        {
            string email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier).Value;
            User user = await _userHelper.GetUserAsync(email);
            if (user == null)
            {
                return NotFound("Error001");
            }
            List<Meeting> meetings = await _context.Meetings
                .Include(m => m.Church)
                .Include(m => m.Assistances)
                .ThenInclude(a => a.User)
                .ThenInclude(u => u.Profession)
                .Where(m => m.Church.Id == user.Church.Id)
                .ToListAsync();
            return Ok(meetings);
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Authorize(Roles = "Teacher")]
        [Route("AddMeetig")]
        public async Task<IActionResult> PostMeeting([FromBody] MeetingRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(
                    new Response
                    {
                        IsSuccess = false,
                        Message = "Bad request",
                        Result = ModelState
                    });
            }
            string email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier).Value;
            User user = await _userHelper.GetUserAsync(email);

            Meeting meeting = await _context
                .Meetings.FirstOrDefaultAsync();

            if (meeting == null)
            {
                return NotFound("Error002");
            }
            if (user != null)
            {
                return BadRequest(
                    new Response
                    {
                        IsSuccess = false,
                        Message = "Error003"
                    });
            }

             var assistance = request.Assistances;

            if (assistance == null)
            {
                return BadRequest(
                    new Response
                    {
                        IsSuccess = false,
                        Message = "Error007"
                    });
            }
            Church church = await _context.Churches.FindAsync(request.Church);

            if (church == null)
            {
                return BadRequest(
                    new Response
                    {
                        IsSuccess = false,
                        Message = "Error006"
                    });
            }
           

            meeting = new Meeting
            {
                Church = user.Church,
                Date = DateTime.Today,
                Assistances = (ICollection<Assistance>)assistance,
                
            };
            _context.Meetings.Update(meeting);
            await _context.SaveChangesAsync();

            return Ok(
                new Response { IsSuccess = true }
                );
        }
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [Route("AddAssistances")]
        [HttpGet]
        public async Task<IActionResult> GetAssistence()
        {
            string email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier).Value;
            User user = await _userHelper.GetUserAsync(email);

            List<Assistance> assistances = await _context.Assistances
                .Include(a => a.User)
                .Include(a => a.IsPresent)
                .Where(a => a.User.Church.Id == user.Church.Id ).ToListAsync();
            return Ok(assistances);

        }
    }
}
