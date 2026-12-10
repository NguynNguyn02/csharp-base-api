using Microsoft.EntityFrameworkCore;
using BaseApi.Domain.Interfaces;
using BaseApi.Domain.Models;
using BaseApi.Infrastructure.Context;

namespace BaseApi.Infrastructure.Repository;

internal class TopicRepository : BaseRepository<Topic>, ITopicRepository
{
    public TopicRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<bool> NameIsExist(string name, Guid? excludeId = null)
    {
        return await _dbSet
            .AsQueryable()
            .AnyAsync(x => x.Name == name && (excludeId == null || x.Id != excludeId));
    }
}
