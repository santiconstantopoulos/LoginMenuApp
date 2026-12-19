using AccesoDatos.ReaderMappers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginMenuApp
{
    public class SqlServerDB : IDisposable
    {
        private readonly string connectionString;
        private SqlConnection _connection;
        private SqlTransaction transaction;

        public SqlServerDB()
        {
            connectionString = "Data Source = (localdb)\\MSSQLLocalDB; Initial Catalog = Usuarios; Integrated Security=SSPI; encrypt = false";
        }

        private SqlConnection Connection
        {
            get
            {
                if (_connection == null)
                {
                    _connection = new SqlConnection(connectionString);
                    _connection.Open();
                }
                return _connection;
            }
        }

        public void BeginTransaction()
        {
            if (transaction != null)
            {
                transaction = Connection.BeginTransaction();
            }
        }

        public void CommitTransaction()
        {
            if (transaction != null)
            {
                transaction.Commit();
                transaction.Dispose();
                transaction = null;
            }
        }

        public void RollbackTransaction()
        {
            if (transaction != null)
            {
                transaction.Rollback();
                transaction.Dispose();
                transaction = null;
            }
        }

        private SqlCommand CrearCommand(string sentencia, SqlParameter[] parameters)
        {
            SqlCommand command = Connection.CreateCommand();
            command.CommandText = sentencia;
            command.Transaction = transaction;
            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }
            return command;
        }

        public List<T> Query<T>(IMapeableDesdeReader<T> mapper, string query, SqlParameter[] parameters = null)
        {
            List<T> resultado = new List<T>();

            SqlCommand cmd = CrearCommand(query, parameters);
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    resultado.Add(mapper.Mapear(reader));
                }
                return resultado;
            }
        }

        public T FirstOrDefault<T>(IMapeableDesdeReader<T> mapper, string query, SqlParameter[] parameters = null) where T : new()
        {
            List<T> resultado = Query(mapper, query, parameters);
            if (resultado.Any())
            {
                return resultado.First();
            }
            return new T();
        }

        public void NonQuery(string sentencia, SqlParameter[] parameters = null)
        {
            CrearCommand(sentencia, parameters).ExecuteNonQuery();
        }

        public T Scalar<T>(string sentencia, SqlParameter[] parameters = null)
        {
            return (T)Convert.ChangeType(CrearCommand(sentencia, parameters).ExecuteScalar(), typeof(T));
        }

        public void Dispose()
        {
            if (transaction != null)
            {
                transaction.Dispose();
                transaction = null;
            }

            if (Connection != null && Connection.State == ConnectionState.Open)
            {
                _connection.Dispose();
                _connection = null;
            }
        }
    }
}