using System.ComponentModel.DataAnnotations;

namespace PolicyManagementSystem.Models;

public class Policy
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Policy Number is required")]
    public string? PolicyNumber { get; set; }

    [Required(ErrorMessage = "Type is required")]
    public string? Type { get; set; }

    [Required(ErrorMessage = "Policy Holder ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please enter a valid Policy Holder ID")]
    public int PolicyHolderId { get; set; }

    public string? DocumentPath { get; set; }

    public DateTime StartDate { get; set; } = DateTime.Now;

    public PolicyHolder? PolicyHolder { get; set; }
}
