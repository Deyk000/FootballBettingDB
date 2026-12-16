using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace FootballBettingDB.Models
{
    [PrimaryKey(nameof(GameId), nameof(PlayerId))]
    public class PlayerStatistics
    {
        [ForeignKey(nameof(Game))]
        public int GameId { get; set; }
        [ForeignKey(nameof(Player))]
        public int PlayerId { get; set; }
        [Required]
        public int ScoredGoals { get; set; }
        [Required]
        public int Assists { get; set; }
        [Required]
        public int MinutesPlayed { get; set; }

        public Game Game { get; set; }
        public Player Player { get; set; }
    }
}
