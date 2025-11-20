using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {
        private readonly IRegionRepository repository;
        private readonly IMapper mapper;

        public RegionsController(IRegionRepository repository,IMapper mapper)
        {
            this.repository = repository;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await repository.GetAllAsync();
            return Ok(mapper.Map<List<RegionDto>>(result));
        }

        [HttpGet]
        [Route("{id:guid}")]
        public async Task<IActionResult> GetById([FromRoute]Guid id)
        {
            var result = await repository.GetByIdAsync(id);

            return result == null ? NotFound() : Ok(mapper.Map<RegionDto>(result));
        }

        [HttpPost]
        [Authorize(Roles = Roles.WRITER)]
        public async Task<IActionResult> CreateRegion([FromBody]AddRegionDto dto)
        {
            var region = mapper.Map<Region>(dto);

            region = await repository.CreateRegionAsync(region);

            var regionDto = mapper.Map<RegionDto>(region);

            return CreatedAtAction(nameof(GetById), new { id = regionDto.Id }, regionDto);
        }

        [HttpPut]
        [Route("{id:guid}")]
        [Authorize(Roles = Roles.WRITER)]
        public async Task<IActionResult> UpdateRegion([FromRoute] Guid id, [FromBody] UpdateRegionDto dto)
        {
            var region = await repository.UpdateRegionAsync(id, dto);

            return region == null ? NotFound() : Ok(mapper.Map<RegionDto>(region));
        }

        [HttpDelete]
        [Route("{id:guid}")]
        [Authorize(Roles = Roles.WRITER)]
        public async Task<IActionResult> DeleteRegion([FromRoute] Guid id)
        {
            var region = await repository.DeleteRegionAsync(id);

            return region == null ? NotFound() : Ok(mapper.Map<RegionDto>(region));
        }
    }
}
