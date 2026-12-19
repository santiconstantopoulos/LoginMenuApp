using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos.Entidad
{
    public class Acceso
    {
        public int Id { get; set; }
        public int IdUsuario { get; set; }
        public int IdPrograma { get; set; }
        public string Parametros { get; set; } = "";
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
    }
}
