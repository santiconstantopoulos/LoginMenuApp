using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos.ReaderMappers
{
    public interface IMapeableDesdeReader<T>
    {
        T Mapear(SqlDataReader reader);
    }
}
