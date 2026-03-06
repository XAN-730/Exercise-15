using System.Data;

namespace UTMMRKT.Core.Repositories;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
