using System.Data;

namespace ERP.Application.Contracts
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection ();
    }
}