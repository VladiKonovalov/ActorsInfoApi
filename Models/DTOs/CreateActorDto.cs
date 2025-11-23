using System.ComponentModel.DataAnnotations;

namespace ActorIAPI.Models.DTOs
{
    public class CreateActorDto
    {
        [Required]
        [MinLength(1)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [Range(1, int.MaxValue)]
        public int Rank { get; set; }
        
        public string Description { get; set; } = string.Empty;
        
        public string ImageUrl { get; set; } = string.Empty;
        
        [Required]
        [MinLength(1)]
        public string Provider { get; set; } = string.Empty;
    }
}

