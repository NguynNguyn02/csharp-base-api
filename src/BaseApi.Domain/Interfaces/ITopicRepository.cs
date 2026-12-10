using BaseApi.Domain.Models;
using BaseApi.Core.Data;

namespace BaseApi.Domain.Interfaces;

public interface ITopicRepository : IRepository<Topic>
{
    Task<bool> NameIsExist(string name, Guid? excludeId = null);
}
