using System.ComponentModel.DataAnnotations;

namespace BrooklynPearlManagement.Models;

public class Guest
{
    [Key]
    public int GuestId { get; set; }

    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    [Phone]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public bool IsActive { get; set; }

    public string FullName() => $"{FirstName} {LastName}";

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
