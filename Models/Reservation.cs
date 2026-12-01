using System.ComponentModel.DataAnnotations;

namespace BrooklynPearlManagement.Models;

public class Reservation
{
    [Key]
    public int ReservationId { get; set; }

    public int GuestId { get; set; }
    public Guest Guest { get; set; } = null!;

    public int TableId { get; set; }
    public DiningTable Table { get; set; } = null!;

    /// <summary>
    /// Full start date-time of the reservation.
    /// End date-time is derived as StartDateTime + 2 hours (fixed duration).
    /// </summary>
    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Party size must be greater than zero.")]
    public int PartySize { get; set; }

    public ReservationStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }
}
