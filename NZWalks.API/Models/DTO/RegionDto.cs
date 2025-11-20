using System.ComponentModel.DataAnnotations;

namespace NZWalks.API.Models.DTO
{
    public class RegionDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string? ImageURL { get; set; }
    }

    public class AddRegionDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [MinLength(3)]
        [MaxLength(3)]
        public string Code { get; set; }
        public string? ImageURL { get; set; }
    }

    public class UpdateRegionDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [MinLength(3)]
        [MaxLength(3)]
        public string Code { get; set; }
        public string? ImageURL { get; set; }
    }

}
