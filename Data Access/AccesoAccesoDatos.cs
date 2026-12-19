using AccesoDatos.DTO;
using AccesoDatos.Entidad;
using AccesoDatos.ReaderMappers;
using AccesoDatos.Transaccionable;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginMenuApp
{
    public class AccesoAccesoDatos : ITransaccionable<Acceso>
    {
        private string InsertQuery => 
            "insert into Acceso(Usuario, Programa, Parametros, FechaDesde, FechaHasta) " +
                    "Values (@Usuario, @Programa, @Parametros, @FechaDesde, @FechaHasta)";

        private string UpdateQuery =>
            "Update Acceso set Usuario = @Usuario, Programa = @Programa, Parametros = @Parametros, " +
            "FechaDesde = @FechaDesde, FechaHasta = @FechaHasta where ID = @Id";

        private string DeleteQuery => "Delete Acceso where ID = @Id";

        private string SelectAccesosPorIdUsuarioQuery => "Select Acceso.ID, Usuario, Programa, Programa.Nombre as NombrePrograma, Acceso.Parametros, "+
                                                        "FechaDesde, FechaHasta, Proceso.Nombre as NombreProceso "+
                                                        "From Acceso inner join Programa on Acceso.Programa = Programa.ID "+
                                                        "inner join Proceso on Proceso.ID = Programa.Proceso " +
                                                        "Where Usuario = @Id";
        
        private SqlServerDB sqlServerDB;
        private AccesoReaderMapper accesoReaderMapper;

        public AccesoAccesoDatos() : this(new SqlServerDB()) { }

        public AccesoAccesoDatos(SqlServerDB sqlServerDB)
        {
            this.sqlServerDB = sqlServerDB;
            this.accesoReaderMapper = new AccesoReaderMapper();
        }

        public int Agregar(Acceso entidad)
        {
            int id = sqlServerDB.Scalar<int>($"{InsertQuery};Select SCOPE_IDENTITY()", GetInsertParameters(entidad));
            entidad.Id = id;
            return id;
        }

        public void Actualizar(Acceso entidad)
        {
            sqlServerDB.NonQuery(UpdateQuery, GetUpdateParameters(entidad));
        }

        public void Eliminar(Acceso entidad)
        {
            sqlServerDB.NonQuery(DeleteQuery, GetIdParameter(entidad));
        }

        private SqlParameter[] GetIdParameter(Acceso entidad)
        {
            return new SqlParameter[]
            {
                new SqlParameter("@Id", entidad.Id)
            };
        }

        private SqlParameter[] GetInsertParameters(Acceso acceso)
        {
            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@Usuario", acceso.IdUsuario),
                new SqlParameter("@Programa", acceso.IdPrograma),
                new SqlParameter("@Parametros", acceso.Parametros)
            };

            SqlParameter parameterFechaDesde = new SqlParameter("@FechaDesde", DBNull.Value);
            if (acceso.FechaDesde.HasValue)
            {
                parameterFechaDesde.Value = acceso.FechaDesde.Value;
            }
            parameters.Add(parameterFechaDesde);

            SqlParameter parameterFechaHasta = new SqlParameter("@FechaHasta", DBNull.Value);
            if (acceso.FechaDesde.HasValue)
            {
                parameterFechaHasta.Value = acceso.FechaHasta.Value;
            }
            parameters.Add(parameterFechaHasta);

            return parameters.ToArray();
        }

        private SqlParameter[] GetUpdateParameters(Acceso entidad)
        {
            List<SqlParameter> parameters = GetInsertParameters(entidad).ToList();
            parameters.AddRange(GetIdParameter(entidad));
            return parameters.ToArray();
        }

        public List<AccesoDTO> ObtenerAccesosPorIdUsuario(int IdUsuario)
        {
            return sqlServerDB.Query(accesoReaderMapper,SelectAccesosPorIdUsuarioQuery, GetIdParameter(IdUsuario));
        }

        private SqlParameter[] GetIdParameter(int idUsuario)
        {
            return new SqlParameter[]
            {
                new SqlParameter("@Id", idUsuario)
            };
        }
    }
}
