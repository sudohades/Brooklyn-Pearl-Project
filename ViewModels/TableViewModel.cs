using System.ComponentModel.DataAnnotations;

namespace BrooklynPearlManagement.ViewModels;

public class TableViewModel
{
    public int? TableId { get; set; }

    [Required(ErrorMessage = "Table number is required.")]
    [StringLength(20, ErrorMessage = "Table number cannot exceed 20 characters.")]
    [Display(Name = "Table Number")]
    public string TableNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Capacity is required.")]
    [Range(1, 100, ErrorMessage = "Capacity must be between 1 and 100.")]
    [Display(Name = "Capacity")]
    public int Capacity { get; set; }

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public string? SearchTerm { get; set; }

    public bool? ShowInactiveOnly { get; set; }
}
