using System.Data;

namespace ERP.Aplicacion.Contracts
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection ();
    }
}