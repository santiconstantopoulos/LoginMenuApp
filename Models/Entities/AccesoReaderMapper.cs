using AccesoDatos.DTO;
using AccesoDatos.Entidad;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoginMenuApp;

namespace AccesoDatos.ReaderMappers
{
    internal class AccesoReaderMapper : IMapeableDesdeReader<AccesoDTO>
    {
        public AccesoReaderMapper() { }

        public AccesoDTO Mapear(SqlDataReader reader)
        {
            return new AccesoDTO()
            {
                Id = Convert.ToInt32(reader["ID"]),
                IdPrograma = Convert.ToInt32(reader["Programa"]),
                NombrePrograma = reader["NombrePrograma"].ToString(),
                Parametros = reader["Parametros"].ToString(),
                FechaDesde = GetFecha(reader["FechaDesde"]),
                FechaHasta = GetFecha(reader["FechaHasta"]),
                NombreProceso = reader["NombreProceso"].ToString()
            };
        }

        private DateTime? GetFecha(object fechaDesdeReader)
        {
            if (Convert.IsDBNull(fechaDesdeReader))
            {
                return null;
            }
            return Convert.ToDateTime(fechaDesdeReader);
        }
    }
}
