using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;

namespace NZWalks.API.Repositories
{
    public interface IRegionRepository
    {
        public Task<List<Region>> GetAllAsync();
        public Task<Region?> GetByIdAsync(Guid id);
        public Task<Region> CreateRegionAsync(Region region);
        public Task<Region?> UpdateRegionAsync(Guid id, UpdateRegionDto dto);
        public Task<Region?> DeleteRegionAsync(Guid id);

    }
}
