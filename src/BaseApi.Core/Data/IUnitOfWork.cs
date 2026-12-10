using System.Threading.Tasks;

namespace BaseApi.Core.Data;

public interface IUnitOfWork
{
    Task<bool> Commit();
}
