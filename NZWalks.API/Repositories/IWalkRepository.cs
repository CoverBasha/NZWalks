using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;

namespace NZWalks.API.Repositories
{
    public interface IWalkRepository
    {
        public Task<List<Walk>> GetAllAsync(string? filterOn = null, string? filterQuery = null,
            string? sortBy = null, bool isAscending = true, int pageNumber = 1, int pageSize = 1000);
        public Task<Walk?> GetByIdAsync(Guid id);
        public Task<Walk> CreateWalkAsync(Walk walk);
        public Task<Walk?> UpdateWalkAsync(Guid id, UpdateWalkDto dto);
        public Task<Walk?> DeleteWalkAsync(Guid id);
    }
}
