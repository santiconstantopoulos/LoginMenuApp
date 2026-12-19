using AccesoDatos.Entidad;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos.ReaderMappers
{
    internal class ProgramaReaderMapper : IMapeableDesdeReader<Programa>
    {
        public ProgramaReaderMapper() { }

        public Programa Mapear(SqlDataReader reader)
        {
            return new Programa()
            {
                Id = Convert.ToInt32(reader["ID"]),
                Nombre = reader["Nombre"].ToString(),
                Ruta = reader["Ruta"].ToString(),
                Parametros = reader["Parametros"].ToString(),
                IdProceso = Convert.ToInt32(reader["Proceso"])
            };
        }
    }
}
