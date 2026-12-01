using System.ComponentModel.DataAnnotations;

namespace BrooklynPearlManagement.Models;

public class DiningTable
{
    [Key]
    public int TableId { get; set; }

    [Required]
    [StringLength(20)]
    public string TableNumber { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Capacity must be greater than zero.")]
    public int Capacity { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
