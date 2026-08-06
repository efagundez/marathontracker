using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MarathonTracker.Contracts.Enums;

namespace MarathonTracker.API.Entities;

[Table("checkpoints")]
public class Checkpoint
{
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Column("km_mark", TypeName = "decimal(5, 2)")]
    public decimal KmMark { get; set; }

    [Column("latitude", TypeName = "decimal(9, 6)")]
    public decimal Latitude { get; set; }

    [Column("longitude", TypeName = "decimal(9, 6)")]
    public decimal Longitude { get; set; }

    [Column("type")]
    public CheckpointType Type { get; set; } = CheckpointType.Split;
}
