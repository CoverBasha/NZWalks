using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NZWalks.API.Models.DTO
{
    public class ImageDto
    {
        public Guid Id { get; set; }
        public IFormFile File { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string Extension { get; set; }
        public long SizeInBytes { get; set; }
        public string Path { get; set; }
    }

    public class ImageUploadDto
    {
        [Required]
        public IFormFile File { get; set; }
        [Required]
        public string Name { get; set; }
        public string? Description { get; set; }

    }
}
