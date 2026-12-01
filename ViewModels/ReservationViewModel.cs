using System.ComponentModel.DataAnnotations;
using BrooklynPearlManagement.Models;

namespace BrooklynPearlManagement.ViewModels;

public class ReservationViewModel
{
    public int? ReservationId { get; set; }

    // GuestId is used by staff when editing existing reservations.
    // New guest self-service booking uses the guest detail fields below instead.
    [Display(Name = "Guest")]
    public int? GuestId { get; set; }

    // New guest self-service fields (used when creating a reservation as a guest)
    [Display(Name = "First Name")]
    [StringLength(100, ErrorMessage = "First name cannot exceed 100 characters.")]
    public string? GuestFirstName { get; set; }

    [Display(Name = "Last Name")]
    [StringLength(100, ErrorMessage = "Last name cannot exceed 100 characters.")]
    public string? GuestLastName { get; set; }

    [Display(Name = "Phone Number")]
    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    [StringLength(30, ErrorMessage = "Phone number cannot exceed 30 characters.")]
    public string? GuestPhoneNumber { get; set; }

    [Display(Name = "Email Address")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(200, ErrorMessage = "Email cannot exceed 200 characters.")]
    public string? GuestEmail { get; set; }

    [Required(ErrorMessage = "Table is required.")]
    [Display(Name = "Table")]
    public int TableId { get; set; }

    [Required(ErrorMessage = "Reservation date is required.")]
    [Display(Name = "Date")]
    public DateTime ReservationDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Start time is required.")]
    [Display(Name = "Start Time")]
    public TimeSpan StartTime { get; set; } = new TimeSpan(10, 0, 0);

    [Required(ErrorMessage = "Party size is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Party size must be greater than zero.")]
    [Display(Name = "Party Size")]
    public int PartySize { get; set; } = 1;

    [Display(Name = "Status")]
    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

    public string? SearchTerm { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public int? FilterGuestId { get; set; }

    public int? FilterTableId { get; set; }

    public ReservationStatus? FilterStatus { get; set; }
}
