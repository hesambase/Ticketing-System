using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Test1.Data;
using Test1.DTOs;
using Test1.Models;

namespace Test1.Controllers
{
    [ApiController]
    [Route("tickets")]
    public class TicketsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public TicketsController(AppDbContext db)
        {
            _db = db;
        }

        // POST /tickets (Employee only)
        [HttpPost]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> CreateTicket([FromBody] CreateTicketRequest req)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userId, out var guid)) return Unauthorized();
            var ticket = new Ticket
            {
                Id = Guid.NewGuid(),
                Title = req.Title,
                Description = req.Description,
                Status = TicketStatus.Open,
                Priority = Enum.Parse<TicketPriority>(req.Priority, true),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                CreatedByUserId = guid
            };
            _db.Tickets.Add(ticket);
            await _db.SaveChangesAsync();
            return Ok(ticket);
        }

        // GET /tickets/my (Employee)
        [HttpGet("my")]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> GetMyTickets()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userId, out var guid)) return Unauthorized();
            var tickets = await _db.Tickets.Where(t => t.CreatedByUserId == guid).ToListAsync();
            return Ok(tickets);
        }

        // GET /tickets (Admin only)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllTickets()
        {
            var tickets = await _db.Tickets.Include(t => t.CreatedByUser).Include(t => t.AssignedToUser).ToListAsync();
            return Ok(tickets);
        }

        // PUT /tickets/{id} (Admin only)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateTicket(Guid id, [FromBody] UpdateTicketRequest req)
        {
            var ticket = await _db.Tickets.FindAsync(id);
            if (ticket == null) return NotFound();
            if (!string.IsNullOrEmpty(req.Status))
                ticket.Status = Enum.Parse<TicketStatus>(req.Status, true);
            if (!string.IsNullOrEmpty(req.Priority))
                ticket.Priority = Enum.Parse<TicketPriority>(req.Priority, true);
            if (!string.IsNullOrEmpty(req.AssignedToUserId) && Guid.TryParse(req.AssignedToUserId, out var adminId))
                ticket.AssignedToUserId = adminId;
            ticket.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Ok(ticket);
        }

        // GET /tickets/stats (Admin only)
        [HttpGet("stats")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetStats()
        {
            var stats = await _db.Tickets
                .GroupBy(t => t.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();
            return Ok(stats);
        }

        // BONUS: GET /tickets/{id} (creator or assigned admin)
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetTicket(Guid id)
        {
            var ticket = await _db.Tickets.Include(t => t.CreatedByUser).Include(t => t.AssignedToUser).FirstOrDefaultAsync(t => t.Id == id);
            if (ticket == null) return NotFound();
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);
            if (ticket.CreatedByUserId.ToString() != userId && (ticket.AssignedToUserId?.ToString() != userId || role != "Admin"))
                return Forbid();
            return Ok(ticket);
        }

        // BONUS: DELETE /tickets/{id} (Admin only)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteTicket(Guid id)
        {
            var ticket = await _db.Tickets.FindAsync(id);
            if (ticket == null) return NotFound();
            _db.Tickets.Remove(ticket);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
