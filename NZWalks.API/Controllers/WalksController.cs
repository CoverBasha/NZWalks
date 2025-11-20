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
    public class WalksController : ControllerBase
    {
        private readonly IWalkRepository repository;
        private readonly IMapper mapper;

        public WalksController(IWalkRepository repository, IMapper mapper)
        {
            this.repository = repository;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? filterOn, [FromQuery] string? filterQuery,
            [FromQuery] string? sortBy, [FromQuery] bool? isAscending = true, int pageNumber = 1, int pageSize = 1000)
        {
            var result = await repository.GetAllAsync(filterOn, filterQuery, sortBy, isAscending ?? true, pageNumber, pageSize);

            return Ok(mapper.Map<List<WalkDto>>(result));
        }

        [HttpGet]
        [Route("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var walk = await repository.GetByIdAsync(id);

            if(walk == null)
                return NotFound();

            return Ok(mapper.Map<WalkDto>(walk));
        }

        [HttpPost]
        [Authorize(Roles = Roles.WRITER)]
        public async Task<IActionResult> Create([FromBody] AddWalkDto dto)
        {
            var walk = mapper.Map<Walk>(dto);

            walk = await repository.CreateWalkAsync(walk);

            var result = mapper.Map<WalkDto>(walk);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut]
        [Route("{id:guid}")]
        [Authorize(Roles = Roles.WRITER)]
        public async Task<IActionResult> Update([FromRoute]Guid id ,[FromBody] UpdateWalkDto dto)
        {
            var walk = await repository.UpdateWalkAsync(id, dto);
            if (walk == null)
                return NotFound();

            return Ok(mapper.Map<WalkDto>(walk));
        }
        [HttpDelete]
        [Route("{id:guid}")]
        [Authorize(Roles = Roles.WRITER)]
        public async Task<IActionResult> Delete([FromRoute]Guid id)
        {
            var walk = await repository.DeleteWalkAsync(id);

            if (walk == null)
                return NotFound();

            return Ok(mapper.Map<WalkDto>(walk));
        }

    }
}
