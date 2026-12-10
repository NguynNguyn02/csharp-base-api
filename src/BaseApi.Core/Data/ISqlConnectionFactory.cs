using System.Data;

namespace BaseApi.Core.Data;

public interface ISqlConnectionFactory
{
    IDbConnection GetOpenConnection();
}
