using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Test1.Models
{
    public enum UserRole
    {
        Employee,
        Admin
    }

    public class User
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public string FullName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string PasswordHash { get; set; }
        [Required]
        public UserRole Role { get; set; }

        public ICollection<Ticket> CreatedTickets { get; set; }
        public ICollection<Ticket> AssignedTickets { get; set; }
    }

    public enum TicketStatus
    {
        Open,
        InProgress,
        Closed
    }

    public enum TicketPriority
    {
        Low,
        Medium,
        High
    }

    public class Ticket
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public string Title { get; set; }
        public string Description { get; set; }
        [Required]
        public TicketStatus Status { get; set; }
        [Required]
        public TicketPriority Priority { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [Required]
        public Guid CreatedByUserId { get; set; }
        [ForeignKey("CreatedByUserId")]
        public User CreatedByUser { get; set; }

        public Guid? AssignedToUserId { get; set; }
        [ForeignKey("AssignedToUserId")]
        public User AssignedToUser { get; set; }
    }
}
