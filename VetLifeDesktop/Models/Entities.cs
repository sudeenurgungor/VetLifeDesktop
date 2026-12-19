using System;

namespace VetLifeDesktop.Models
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class User : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "Veterinarian"; // "Admin" or "Veterinarian"
    }

    public class Owner : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class Pet : BaseEntity
    {
        public int OwnerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty;
        public string Breed { get; set; } = string.Empty;
        public int Age { get; set; }
        public string ChipNumber { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;
    }

    public class Appointment : BaseEntity
    {
        public int PetId { get; set; }
        public int VetId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending"; // "Pending", "Completed", "Cancelled"
        public string PetName { get; set; } = string.Empty;
        public string VetName { get; set; } = string.Empty;
    }

    public class Treatment : BaseEntity
    {
        public int PetId { get; set; }
        public string Diagnosis { get; set; } = string.Empty;
        public string ProcedureDetails { get; set; } = string.Empty;
        public decimal Fee { get; set; }
        public DateTime? NextVaccineDate { get; set; }
        public string PetName { get; set; } = string.Empty;
    }
}