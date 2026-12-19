using AccesoDatos.DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos.ReaderMappers
{
    internal class UsuarioDTOReaderMapper : IMapeableDesdeReader<UsuarioDTO>
    {
        public UsuarioDTOReaderMapper() { }

        public UsuarioDTO Mapear(SqlDataReader reader)
        {
            return new UsuarioDTO()
            {
                Id = Convert.ToInt32(reader["ID"]),
                DNI = reader["DNI"].ToString(),
                Apodo = reader["Apodo"].ToString(),
                Nombre = reader["Nombre"].ToString(),
                Apellido = reader["Apellido"].ToString(),
                Bloqueado = Convert.ToBoolean(reader["Bloqueado"]),
                DirectorioInicio = reader["DirectorioInicio"].ToString(),
                IdSector = Convert.ToInt32(reader["Sector"]),
                NombreSector = reader["NombreSector"].ToString()
            };
        }
    }
}
