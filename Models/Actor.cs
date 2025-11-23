using System.ComponentModel.DataAnnotations;

namespace ActorIAPI.Models
{
    public class Actor
    {
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        public int Rank { get; set; } // Unique per actor
        
        public string Description { get; set; } = string.Empty;
        
        public string ImageUrl { get; set; } = string.Empty;
        
        [Required]
        public string Provider { get; set; } = string.Empty; // IMDb, Rotten Tomatoes, etc
    }
}

