using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Test1.Data;
using Test1.Controllers;
using Test1.Models;

namespace Test1.Controllers
{
    [ApiController]
    [Route("seed")]
    public class SeedController : ControllerBase
    {
        private readonly AppDbContext _db;
        public SeedController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost("users")]
        public async Task<IActionResult> SeedUsers()
        {
            if (await _db.Users.AnyAsync()) return BadRequest("Users already exist.");
            var admin = new User
            {
                Id = Guid.NewGuid(),
                FullName = "Admin Test",
                Email = "admin@Test",
                PasswordHash = AuthController.HashPassword("adminTest"),
                Role = UserRole.Admin
            };
            var employee = new User
            {
                Id = Guid.NewGuid(),
                FullName = "Employee Test",
                Email = "employee@Test",
                PasswordHash = AuthController.HashPassword("employeeTest"),
                Role = UserRole.Employee
            };
            _db.Users.Add(admin);
            _db.Users.Add(employee);
            await _db.SaveChangesAsync();
            return Ok(new { AdminEmail = admin.Email, EmployeeEmail = employee.Email });
        }
    }
}
