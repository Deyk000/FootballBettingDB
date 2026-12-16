using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FootballBettingDB.Models
{
    public class Team
    {
        [Key]
        public int TeamId { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [MaxLength(300)]
        public string LogoUrl { get; set; }
        [Required]
        [MaxLength(10)]
        public string Initials { get; set; }
        [Required]
        public decimal Budget { get; set; }
        [Required]
        public int PrimaryKitColorId { get; set; }
        [Required]
        public int SecondaryKitColorId { get; set; }
        [Required]
        [ForeignKey(nameof(Town))]
        public int TownId { get; set; }

        [ForeignKey(nameof(PrimaryKitColorId))]
        public Color PrimaryKitColor { get; set; }
        [ForeignKey(nameof(SecondaryKitColorId))]
        public Color SecondaryKitColor { get; set; }
        public Town Town { get; set; }
        public ICollection<Player> Players { get; set; } = new List<Player>();
        public ICollection<Game> HomeGames { get; set; } = new List<Game>();
        public ICollection<Game> AwayGames { get; set; } = new List<Game>();
    }
}
