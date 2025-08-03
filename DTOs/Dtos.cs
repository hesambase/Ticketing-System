using System.ComponentModel.DataAnnotations;

namespace Test1.DTOs
{
    public class LoginRequest
    {
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }

    public class LoginResponse
    {
        public string Token { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
    }

    public class CreateTicketRequest
    {
        [Required]
        public string Title { get; set; }
        public string Description { get; set; }
        [Required]
        public string Priority { get; set; }
    }

    public class UpdateTicketRequest
    {
        public string Status { get; set; }
        public string Priority { get; set; }
        public string AssignedToUserId { get; set; }
    }
}
