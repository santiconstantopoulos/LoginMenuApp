using AccesoDatos.DTO;
using AccesoDatos.Entidad;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos.ReaderMappers
{
    internal class UsuarioReaderMapper : IMapeableDesdeReader<Usuario>
    {
        public UsuarioReaderMapper() { }

        public Usuario Mapear(SqlDataReader reader)
        {
            return new Usuario()
            {
                Id = Convert.ToInt32(reader["ID"]),
                DNI = reader["DNI"].ToString(),
                Nombre = reader["Nombre"].ToString(),
                Apellido = reader["Apellido"].ToString(),
                Apodo = reader["Apodo"].ToString(),
                Contraseña = reader["Contraseña"].ToString(),
                Bloqueado = Convert.ToBoolean(reader["Bloqueado"]),
                DirectorioInicio = reader["DirectorioInicio"].ToString(),
                IdSector = Convert.ToInt32(reader["Sector"]),
                Sector = new Sector()
                {
                    Id = Convert.ToInt32(reader["Sector"]),
                    Nombre = reader["NombreSector"].ToString()
                }
            };
        }
    }
}

