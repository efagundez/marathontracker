using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MarathonTracker.Contracts.Enums;
using Microsoft.EntityFrameworkCore;

namespace MarathonTracker.API.Entities;

[Table("runners")]
[Index(nameof(BibNumber), IsUnique = true)]
public class Runner
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [Column("bib_number")]
    [StringLength(50)]
    public string BibNumber { get; set; } = string.Empty;

    [Required]
    [Column("full_name")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [Column("category")]
    [StringLength(50)]
    public string Category { get; set; } = "General";

    [Required]
    [Column("country_code")]
    [StringLength(3)]
    public string CountryCode { get; set; } = "USA";

    [Column("status")]
    public RunnerStatus Status { get; set; } = RunnerStatus.Registered;
}
