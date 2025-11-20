using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;

namespace NZWalks.API.Repositories
{
    public class RegionRepository : IRegionRepository
    {
        private readonly NZWalksDbContext context;
        private readonly IMapper mapper;

        public RegionRepository(NZWalksDbContext context,IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        

        public async Task<List<Region>> GetAllAsync()
        {
            var result = await context.Regions.ToListAsync();
            return result;
        }

        public async Task<Region?> GetByIdAsync(Guid id)
        {
            var result = await context.Regions.SingleOrDefaultAsync(r => r.Id == id);
            return result;
        }
        public async Task<Region> CreateRegionAsync(Region region)
        {
            await context.Regions.AddAsync(region);
            await context.SaveChangesAsync();
            return region;
        }

        public async Task<Region?> UpdateRegionAsync(Guid id, UpdateRegionDto dto)
        {
            var region = await context.Regions.SingleOrDefaultAsync(r => r.Id == id);

            if (region == null)
                return null;

            mapper.Map(dto, region);

            await context.SaveChangesAsync();
            return region;
        }

        public async Task<Region?> DeleteRegionAsync(Guid id)
        {
            var region = await context.Regions.SingleOrDefaultAsync(r => r.Id == id);

            if (region == null)
                return null;

            context.Regions.Remove(region);
            await context.SaveChangesAsync();
            return region;
        }
    }
}
