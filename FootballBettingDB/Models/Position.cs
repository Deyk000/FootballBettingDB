using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FootballBettingDB.Models
{
    public class Position
    {
        [Key]
        public int PositionId { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        public ICollection<Player> Players { get; set; } = new List<Player>();
    }
}
