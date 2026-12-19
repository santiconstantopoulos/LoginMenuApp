using AccesoDatos.Entidad;
using AccesoDatos.ReaderMappers;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginMenuApp
{
    public class ProgramaAccesoDatos
    {
        private string SelectObtenerTodos => "Select ID, Nombre, Ruta, Parametros, Proceso from Programa ";


        private SqlServerDB sqlServerDB;
        private ProgramaReaderMapper mapper;

        public ProgramaAccesoDatos()
        {
            this.sqlServerDB = new SqlServerDB();
            mapper = new ProgramaReaderMapper();
        }

        public List<Programa> ObtenerTodos()
        {
            return sqlServerDB.Query(mapper, SelectObtenerTodos);
        }

        public Programa ObtenerPorId(int id)
        {
            return sqlServerDB.Query(mapper, SelectObtenerTodos + "WHERE Programa.ID = " + id.ToString()).FirstOrDefault();
        }

    }
}
