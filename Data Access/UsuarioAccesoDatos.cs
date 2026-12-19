using AccesoDatos.DTO;
using AccesoDatos.Entidad;
using AccesoDatos.ReaderMappers;
using AccesoDatos.Transaccionable;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace LoginMenuApp
{
    public class UsuarioAccesoDatos : ITransaccionable<Usuario>
    {
        private string SelectObtenerTodos =>
            "Select Usuario.ID, DNI, Apodo, usuario.Nombre, Apellido, Contraseña, Bloqueado, DirectorioInicio, Sector, Sector.Nombre as NombreSector " +
                    "from Usuario inner join Sector " +
                    "on Usuario.Sector = Sector.ID";

        private string SelectObtenerPorId => SelectObtenerTodos + " where ID = @Id";

        private string SelectObtenerPorApodo => SelectObtenerTodos + " where Apodo = @Apodo";

        private string InsertQuery =>
            "insert into Usuario(DNI, Apodo, Nombre, Apellido, Contraseña, Bloqueado, DirectorioInicio, Sector) " +
                    "Values (@DNI, @Apodo, @Nombre, @Apellido, @Contraseña, @Bloqueado, @DirectorioInicio, @Sector)";

        private string UpdateQuery => "Update Usuario set DNI = @DNI, Apodo = @Apodo, Nombre = @Nombre, " +
                    "Apellido = @Apellido, Bloqueado = @Bloqueado, DirectorioInicio = @DirectorioInicio, Sector = @Sector where ID = @Id";

        private string UpdateContraseña => "Update Usuario set Contraseña = @Contraseña where ID = @Id";

        private string DeleteQuery => "Delete Usuario where ID = @Id";

        private SqlServerDB sqlServerDB;
        private UsuarioDTOReaderMapper usuarioMapperDTO;
        private UsuarioReaderMapper usuarioMapperEntidad;

        public UsuarioAccesoDatos() : this(new SqlServerDB()) { }

        public UsuarioAccesoDatos(SqlServerDB sqlServerDB)
        {
            this.sqlServerDB = sqlServerDB;
            usuarioMapperDTO = new UsuarioDTOReaderMapper();
            usuarioMapperEntidad = new UsuarioReaderMapper();
        }

        public List<UsuarioDTO> ObtenerTodos()
        {
            return sqlServerDB.Query(usuarioMapperDTO, SelectObtenerTodos);
        }

        public UsuarioDTO ObtenerPorId(int id)
        {
            return sqlServerDB.FirstOrDefault(usuarioMapperDTO, SelectObtenerPorId, GetIdParameter(id));
        }

        private SqlParameter[] GetIdParameter(int id)
        {
            return new SqlParameter[]
            {
                new SqlParameter("@Id", id)
            };
        }

        public Usuario ObtenerPorApodo(string apodo)
        {
            return sqlServerDB.FirstOrDefault(usuarioMapperEntidad, SelectObtenerPorApodo, GetApodoParameter(apodo));
        }

        private SqlParameter[] GetApodoParameter(string apodo)
        {
            return new SqlParameter[]
            {
                new SqlParameter("@Apodo", apodo)
            };
        }

        public int Agregar(Usuario entidad)
        {
            int id = sqlServerDB.Scalar<int>($"{InsertQuery};Select SCOPE_IDENTITY()", GetInsertParameters(entidad));
            entidad.Id = id;
            return id;
        }

        public void Actualizar(Usuario entidad)
        {
            sqlServerDB.NonQuery(UpdateQuery, GetUpdateParameters(entidad));
        }

        public void Eliminar(Usuario entidad)
        {
            sqlServerDB.NonQuery(DeleteQuery, GetIdParameter(entidad.Id));
        }

        public SqlParameter[] GetInsertParameters(Usuario usuario)
        {
            return new SqlParameter[]
            {
                new SqlParameter("@DNI", usuario.DNI),
                GetApodoParameter(usuario.Apodo).First(),
                new SqlParameter("@Nombre", usuario.Nombre),
                new SqlParameter("@Apellido", usuario.Apellido),
                new SqlParameter("@Contraseña", usuario.Contraseña),
                new SqlParameter("@Bloqueado", usuario.Bloqueado),
                new SqlParameter("@DirectorioInicio", usuario.DirectorioInicio),
                new SqlParameter("@Sector", usuario.IdSector)
            };
        }

        public SqlParameter[] GetUpdateParameters(Usuario usuario)
        {
            List<SqlParameter> parameters = GetInsertParameters(usuario).ToList();
            parameters.AddRange(GetIdParameter(usuario.Id));
            return parameters.ToArray();
        }

        public void CambiarContraseña(int idUsuario, string nuevaContraseña)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                GetIdParameter(idUsuario).First(),
                new SqlParameter("@Contraseña", nuevaContraseña)
            };
            sqlServerDB.NonQuery(UpdateContraseña, parameters);
        }
    }
}
