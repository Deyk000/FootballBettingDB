using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FootballBettingDB.Models
{
    public class Player
    {
        [Key]
        public int PlayerId { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        public int SquadNumber { get; set; }
        [Required]
        [ForeignKey(nameof(Team))]
        public int TeamId { get; set; }
        [Required]
        [ForeignKey(nameof(Position))]
        public int PositionId { get; set; }
        [Required]
        public bool IsInjured { get; set; }
        public Team Team { get; set; }
        public Position Position { get; set; }
        public ICollection<PlayerStatistics> PlayerStatistics { get; set; } = new List<PlayerStatistics>();
    }
}
