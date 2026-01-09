using System.ComponentModel.DataAnnotations;

namespace PolicyManagementSystem.Models;

public class PolicyHolder
{
    public int Id { get; set; }

    [Required]
    public string? FullName { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    public ICollection<Policy>? Policies { get; set; }
}
