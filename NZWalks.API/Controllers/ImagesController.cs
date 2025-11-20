using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;
using System.Threading.Tasks;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IImageRepository repository;

        public ImagesController(IMapper mapper,IImageRepository repository)
        {
            this.mapper = mapper;
            this.repository = repository;
        }

        [HttpPost]
        [Route("Upload")]
        public async Task<IActionResult> Upload([FromForm] ImageUploadDto dto)
        {
            validateUpload(dto);
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var image = new Image
            {
                Name = dto.Name,
                Description = dto.Description,
                Extension = Path.GetExtension(dto.File.FileName),
                SizeInBytes = dto.File.Length,
                File = dto.File
            };

            image = await repository.Upload(image);

            var result = new ImageDto
            {
                Id = image.Id,
                Name = image.Name,
                Description = image.Description,
                File = image.File,
                SizeInBytes = image.SizeInBytes,
                Extension = image.Extension,
                Path = image.Path
            };

            return image == null ? BadRequest() : Ok(result);

        }

        void validateUpload(ImageUploadDto dto)
        {
            var allowedExt = new string[] { ".jpg", ".jpeg", ".png" };

            if (!allowedExt.Contains(Path.GetExtension(dto.File.FileName).ToLower()))
                ModelState.AddModelError("file", "Format not supported");

            if (dto.File.Length > 1048576*10)
                ModelState.AddModelError("file", "Image size too big");


                
        }
    }
}
